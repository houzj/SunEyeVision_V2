
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1f00(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined8 *local_78;
  undefined8 *puStack_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_60 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  iVar1 = *(int *)(param_4 + 0x28);
  while (iVar1 != 1) {
    cVar4 = FUN_1801cf320(param_4,param_3);
    if (cVar4 == '\0') {
      return 0;
    }
    iVar1 = *(int *)(param_4 + 0x28);
  }
  if (*(char *)(param_4 + 0xf9) == '\0') {
    if ((*(char *)(param_1 + 0x18) != '\0') ||
       (cVar4 = (**(code **)(*param_3 + 0x38))(param_3), cVar4 != '\0')) {
      return 1;
    }
    local_78 = (undefined8 *)0x0;
    puStack_70 = (undefined8 *)0x0;
    local_68 = 0;
    FUN_180169e40(param_3,&local_78);
    uVar5 = FUN_180168420(local_38,&local_78,&DAT_18022902c);
    uVar5 = FUN_180150750(&local_58,"Message missing required fields: ",uVar5);
    FUN_1801d4640(param_4,0xffffffff,0,uVar5);
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
    puVar3 = puStack_70;
    puVar2 = local_78;
    if (local_78 != (undefined8 *)0x0) {
      for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
        if (0xf < (ulonglong)puVar2[3]) {
          operator_delete((void *)*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
      }
      operator_delete(local_78);
    }
  }
  return 0;
}

