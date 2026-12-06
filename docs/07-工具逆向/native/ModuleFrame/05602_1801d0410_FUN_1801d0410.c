
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d0410(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [16];
  undefined8 local_78;
  undefined8 local_70;
  undefined1 *local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (lVar1 != 0) {
    uVar3 = FUN_1801d1d70(lVar1,param_4);
    *(undefined8 *)(param_1 + 0x10) = uVar3;
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  cVar2 = FUN_1801d1670(param_1,&local_58);
  if (cVar2 != '\0') {
    local_68 = local_88;
    local_70 = 0xf;
    local_78 = 0;
    local_88[0] = 0;
    if (*(int *)(param_4 + 0x40) == 3) {
      FUN_180006470(local_88,&local_58,0);
      uVar3 = (**(code **)(*param_3 + 0x250))(param_3,param_2,param_4,0);
      cVar2 = FUN_1801d1420(param_1,uVar3,local_88);
    }
    else {
      FUN_180006470(local_88,&local_58,0,0xffffffffffffffff);
      uVar3 = (**(code **)(*param_3 + 0x130))(param_3,param_2,param_4,0);
      cVar2 = FUN_1801d1420(param_1,uVar3,local_88);
    }
    if (cVar2 != '\0') {
      *(longlong *)(param_1 + 0x10) = lVar1;
      uVar3 = 1;
      goto LAB_1801d0528;
    }
  }
  uVar3 = 0;
LAB_1801d0528:
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  return uVar3;
}

