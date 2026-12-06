
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018b500(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_a8 [32];
  undefined1 *local_88;
  undefined4 local_78;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_78 = 0;
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lVar5 = 0;
    do {
      FUN_18018b690(param_1,(longlong)iVar4 * 0x90 + *(longlong *)(param_2 + 0x88),
                    *(undefined8 *)(lVar5 + 8 + *(longlong *)(param_3 + 0xb8)));
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
    } while (iVar4 < *(int *)(param_2 + 0x78));
  }
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x48)) {
    lVar5 = 0;
    do {
      FUN_18018b8d0(param_1,(longlong)iVar4 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(lVar5 + 8 + *(longlong *)(param_3 + 0x70)));
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
    } while (iVar4 < *(int *)(param_2 + 0x48));
  }
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x58)) {
    lVar6 = 0;
    lVar5 = 0;
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_3 + 0x88) + 8 + lVar5);
      lVar2 = *(longlong *)(param_2 + 0x60);
      if ((0 < *(int *)(lVar2 + 0x2c + lVar6)) &&
         (*(int *)(*(longlong *)(lVar2 + 0x30 + lVar6) + 0x10) != 0)) {
        uVar3 = *(undefined8 *)(lVar2 + 8 + lVar6);
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
        FUN_180006300(&local_68,"The first enum value must be zero in proto3.",0x2c);
        local_88 = &local_68;
        FUN_180176450(param_1,uVar3,uVar1,9);
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
      lVar6 = lVar6 + 0x38;
    } while (iVar4 < *(int *)(param_2 + 0x58));
  }
  return;
}

