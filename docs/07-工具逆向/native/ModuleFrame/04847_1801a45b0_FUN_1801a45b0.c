
undefined8 FUN_1801a45b0(longlong param_1,int param_2,longlong *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong local_58;
  longlong local_50;
  undefined8 local_48;
  int local_40;
  undefined8 local_3c;
  undefined2 local_34;
  int local_30;
  undefined4 local_2c;
  undefined4 local_28;
  undefined4 local_24;
  undefined4 local_20;
  undefined4 local_1c;
  undefined8 local_18;
  undefined8 uStack_10;
  
  local_50 = param_2 + param_1;
  local_48 = 0;
  local_3c = 0;
  local_34 = 0;
  local_2c = 0;
  local_28 = 0x4000000;
  local_24 = 0x2000000;
  local_20 = DAT_1802a6068;
  local_1c = DAT_1802a6068;
  local_18 = 0;
  uStack_10 = 0;
  local_58 = param_1;
  local_40 = param_2;
  local_30 = param_2;
  (**(code **)(*param_3 + 0x30))(param_3);
  cVar1 = (**(code **)(*param_3 + 0x50))(param_3,&local_58);
  if ((cVar1 == '\0') || ((char)local_34 == '\0')) {
    uVar2 = 0;
  }
  else {
    uVar2 = 1;
  }
  FUN_1801a5bd0(&local_58);
  return uVar2;
}

