
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018abb0(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  bool bVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  int iVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 auStack_d8 [32];
  undefined1 *local_b8;
  undefined8 local_a8;
  longlong local_a0;
  ulonglong local_98;
  undefined8 local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_98 = local_98 & 0xffffffff00000000;
  iVar7 = 0;
  local_a8 = param_1;
  local_a0 = param_3;
  if (0 < *(int *)(param_2 + 9)) {
    lVar8 = 0;
    do {
      FUN_18018b180(param_1,(longlong)iVar7 * 0xa8 + param_2[10],
                    *(undefined8 *)(*(longlong *)(param_3 + 0x70) + 8 + lVar8));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 9));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xb)) {
    lVar8 = 0;
    do {
      FUN_18018a5d0(param_1,(longlong)iVar7 * 0x38 + param_2[0xc],
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0x88)));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 0xb));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xd)) {
    lVar9 = 0;
    lVar8 = 0;
    do {
      local_98 = *(ulonglong *)(*(longlong *)(param_3 + 0xa0) + 8 + lVar8);
      lVar1 = param_2[0xe];
      lVar5 = *(longlong *)(lVar1 + 0x10 + lVar9);
      if ((((lVar5 != 0) &&
           (lVar2 = *(longlong *)(lVar5 + 0x90), lVar4 = FUN_1801c6f00(), lVar2 != lVar4)) &&
          (*(int *)(*(longlong *)(lVar5 + 0x90) + 0x44) == 3)) &&
         ((lVar5 = *(longlong *)(*(longlong *)(lVar1 + 0x10 + lVar9) + 0x90),
          *(char *)(lVar5 + 0x43) != '\0' || (*(char *)(lVar5 + 0x78) != '\0')))) {
        uVar6 = *(undefined8 *)(lVar1 + 8 + lVar9);
        local_70 = 0xf;
        local_78 = 0;
        local_88 = 0;
        FUN_180006300(&local_88,
                      "Files with optimize_for = LITE_RUNTIME cannot define services unless you set both options cc_generic_services and java_generic_sevices to false."
                      ,0x90);
        local_b8 = &local_88;
        FUN_180176450(local_a8,uVar6,local_98,0);
        if (0xf < local_70) {
          operator_delete((void *)CONCAT71(uStack_87,local_88));
        }
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
      lVar9 = lVar9 + 0x30;
      param_1 = local_a8;
      param_3 = local_a0;
    } while (iVar7 < *(int *)(param_2 + 0xd));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xf)) {
    lVar8 = 0;
    do {
      FUN_18018a9e0(param_1,(longlong)iVar7 * 0x90 + param_2[0x11],
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0xb8)));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 0xf));
  }
  lVar8 = param_2[0x12];
  lVar9 = FUN_1801c6f00();
  if (((lVar8 == lVar9) || (*(int *)(param_2[0x12] + 0x44) != 3)) &&
     (iVar7 = 0, 0 < *(int *)(param_2 + 3))) {
    lVar8 = 0;
    do {
      lVar9 = *(longlong *)(lVar8 + param_2[4]);
      if (((lVar9 == 0) ||
          (lVar1 = *(longlong *)(lVar9 + 0x90), lVar5 = FUN_1801c6f00(), lVar1 == lVar5)) ||
         (*(int *)(*(longlong *)(lVar9 + 0x90) + 0x44) != 3)) {
        bVar3 = false;
      }
      else {
        bVar3 = true;
      }
      if (bVar3) {
        uVar6 = FUN_18016e4c0(local_68,
                              "Files that do not use optimize_for = LITE_RUNTIME cannot import files which do use this option.  This file is not lite, but it imports \""
                              ,**(undefined8 **)(param_2[4] + (longlong)iVar7 * 8));
        local_b8 = (undefined1 *)FUN_18001f730(&local_88,uVar6,"\" which is.");
        FUN_180176450(param_1,*param_2,param_3,9);
        if (0xf < local_70) {
          operator_delete((void *)CONCAT71(uStack_87,local_88));
        }
        local_70 = 0xf;
        local_78 = 0;
        local_88 = 0;
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
        break;
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 3));
  }
  if (*(int *)((longlong)param_2 + 0x7c) == 3) {
    FUN_18018b500(param_1,param_2,param_3);
  }
  return;
}

