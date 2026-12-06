
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016cfc0(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  int *piVar4;
  int iVar5;
  undefined8 uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined8 local_90;
  int *local_88;
  undefined4 local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar9 = 0;
  local_80 = 0;
  if (param_1 == param_3) {
    if (param_2 != param_4) {
      if (*param_4 == *param_2) {
        lVar2 = param_2[2];
        param_2[2] = param_4[2];
        param_4[2] = lVar2;
        lVar2 = param_2[1];
        *(int *)(param_2 + 1) = (int)param_4[1];
        *(int *)(param_4 + 1) = (int)lVar2;
        uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
        *(undefined4 *)((longlong)param_2 + 0xc) = *(undefined4 *)((longlong)param_4 + 0xc);
        *(undefined4 *)((longlong)param_4 + 0xc) = uVar1;
      }
      else {
        FUN_180168580(param_2,param_4);
      }
    }
  }
  else {
    local_98 = 0;
    local_90 = 0;
    local_88 = (int *)0x0;
    if (&local_98 != param_2) {
      if (*param_2 == 0) {
        local_88 = (int *)param_2[2];
        param_2[2] = 0;
        lVar2 = param_2[1];
        *(undefined4 *)(param_2 + 1) = 0;
        local_90 = CONCAT44(*(undefined4 *)((longlong)param_2 + 0xc),(int)lVar2);
        *(undefined4 *)((longlong)param_2 + 0xc) = 0;
      }
      else {
        FUN_180168580(&local_98);
      }
    }
    iVar5 = (**(code **)(*param_3 + 0x10))(param_3,param_4);
    uVar8 = uVar9;
    if (0 < iVar5) {
      do {
        uVar6 = FUN_1801682b0(param_3,&local_70,param_4,uVar8);
        FUN_1801680f0(param_1,param_2,uVar6);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        uVar7 = (int)uVar8 + 1;
        uVar8 = (ulonglong)uVar7;
      } while ((int)uVar7 < iVar5);
    }
    iVar5 = (**(code **)(*param_1 + 0x10))(param_1,param_2);
    (**(code **)(*param_3 + 0x20))(param_3,param_4);
    uVar8 = uVar9;
    if (0 < (longlong)iVar5) {
      do {
        local_58 = 0xf;
        local_60 = 0;
        local_70 = 0;
        FUN_180006470(&local_70,*(undefined8 *)(local_88 + uVar8 * 2 + 2),0,0xffffffffffffffff);
        (**(code **)(*param_3 + 0x30))(param_3,param_4);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        uVar8 = uVar8 + 1;
      } while ((longlong)uVar8 < (longlong)iVar5);
    }
    piVar4 = local_88;
    if ((local_88 != (int *)0x0) && (local_98 == 0)) {
      iVar5 = *local_88;
      if (0 < (longlong)iVar5) {
        do {
          puVar3 = *(undefined8 **)(piVar4 + uVar9 * 2 + 2);
          if (puVar3 != (undefined8 *)0x0) {
            if (0xf < (ulonglong)puVar3[3]) {
              operator_delete((void *)*puVar3);
            }
            puVar3[3] = 0xf;
            puVar3[2] = 0;
            *(undefined1 *)puVar3 = 0;
            operator_delete(puVar3);
          }
          uVar9 = uVar9 + 1;
        } while ((longlong)uVar9 < (longlong)iVar5);
      }
      operator_delete__(local_88);
    }
  }
  return;
}

