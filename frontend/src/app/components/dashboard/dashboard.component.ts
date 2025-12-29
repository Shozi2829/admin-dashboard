import { Component } from '@angular/core';

interface KpiCard {
  title: string;
  value: string;
  change: string;
  changeType: 'positive' | 'negative' | 'neutral';
  icon: string;
  color: string;
}

interface ChartData {
  labels: string[];
  data: number[];
  colors: string[];
}

interface RecentActivity {
  user: string;
  action: string;
  time: string;
  avatar: string;
}

interface SystemStatus {
  name: string;
  status: 'online' | 'offline' | 'warning';
  uptime: string;
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent {

  kpiCards: KpiCard[] = [
    {
      title: 'Total Revenue',
      value: '$124,563',
      change: '+12.5%',
      changeType: 'positive',
      icon: 'attach_money',
      color: '#4CAF50'
    },
    {
      title: 'Active Users',
      value: '2,847',
      change: '+8.2%',
      changeType: 'positive',
      icon: 'people',
      color: '#2196F3'
    },
    {
      title: 'Orders',
      value: '1,429',
      change: '+15.3%',
      changeType: 'positive',
      icon: 'shopping_cart',
      color: '#FF9800'
    },
    {
      title: 'Conversion Rate',
      value: '3.24%',
      change: '-2.1%',
      changeType: 'negative',
      icon: 'trending_up',
      color: '#9C27B0'
    }
  ];

  revenueChart: ChartData = {
    labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
    data: [12000, 19000, 15000, 25000, 22000, 30000],
    colors: ['#4CAF50', '#2196F3', '#FF9800', '#9C27B0']
  };

  userGrowthChart: ChartData = {
    labels: ['Week 1', 'Week 2', 'Week 3', 'Week 4'],
    data: [120, 180, 250, 320],
    colors: ['#2196F3']
  };

  recentActivities: RecentActivity[] = [
    {
      user: 'Victor Hugo',
      action: 'Created new order #1234',
      time: '2 minutes ago',
      avatar: 'JD'
    },
    {
      user: 'Sarah Wilson',
      action: 'Updated user profile',
      time: '5 minutes ago',
      avatar: 'SW'
    },
    {
      user: 'Mike Johnson',
      action: 'Added new product',
      time: '10 minutes ago',
      avatar: 'MJ'
    },
    {
      user: 'Emma Davis',
      action: 'Processed refund',
      time: '15 minutes ago',
      avatar: 'ED'
    },
    {
      user: 'Alex Brown',
      action: 'Updated system settings',
      time: '20 minutes ago',
      avatar: 'AB'
    }
  ];

  systemStatus: SystemStatus[] = [
    {
      name: 'API Server',
      status: 'online',
      uptime: '99.9%'
    },
    {
      name: 'Database',
      status: 'online',
      uptime: '99.8%'
    },
    {
      name: 'Cache Server',
      status: 'warning',
      uptime: '98.5%'
    },
    {
      name: 'Email Service',
      status: 'online',
      uptime: '99.7%'
    }
  ];

  quickActions = [
    { label: 'Add User', icon: 'person_add', color: '#2196F3' },
    { label: 'Create Order', icon: 'add_shopping_cart', color: '#4CAF50' },
    { label: 'View Reports', icon: 'analytics', color: '#FF9800' },
    { label: 'Settings', icon: 'settings', color: '#9C27B0' }
  ];
}
