
undefined8 FUN_1801a5750(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong local_res8;
  undefined8 uVar2;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined4 local_38;
  undefined2 local_34;
  undefined8 local_30;
  undefined4 local_28;
  undefined4 local_24;
  undefined4 local_20;
  undefined4 local_1c;
  undefined8 local_18;
  undefined8 uStack_10;
  
  uVar2 = 0xfffffffffffffffe;
  local_58 = 0;
  uStack_50 = 0;
  local_40 = 0;
  local_38 = 0;
  local_34 = 0;
  local_30 = 0x7fffffff;
  local_28 = 0x4000000;
  local_24 = 0x2000000;
  local_20 = DAT_1802a6068;
  local_1c = DAT_1802a6068;
  local_18 = 0;
  uStack_10 = 0;
  local_48 = param_2;
  FUN_1801a6d00(&local_58);
  if (*param_1 != 0) {
    FUN_1801a50f0(param_1);
  }
  local_res8 = 0;
  cVar1 = FUN_1801a2bc0(&local_58,&local_res8,param_3,param_4,uVar2);
  if ((cVar1 == '\0') || ((char)local_34 == '\0')) {
    if (local_res8 != 0) {
      FUN_1801a50f0(&local_res8);
    }
  }
  else {
    FUN_1801a55a0(param_1,&local_res8);
    if (local_res8 != 0) {
      FUN_1801a50f0(&local_res8);
    }
    if ((char)local_34 != '\0') {
      uVar2 = 1;
      goto LAB_1801a581c;
    }
  }
  uVar2 = 0;
LAB_1801a581c:
  FUN_1801a5bd0(&local_58);
  return uVar2;
}

