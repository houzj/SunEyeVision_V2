
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a3010(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  void *pvVar7;
  int iVar8;
  longlong lVar9;
  int iVar10;
  undefined1 auStack_b8 [32];
  int local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined8 local_80;
  longlong *local_78;
  void *local_70;
  longlong lStack_68;
  undefined8 local_60;
  longlong local_58 [2];
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_90 = param_1;
  local_88 = param_2;
  local_80 = param_3;
  plVar4 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,local_58);
  lVar1 = *plVar4;
  plVar4 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar10 = 0;
  local_78 = plVar4;
  if (0 < *(int *)(lVar1 + 0x2c)) {
    lVar9 = 0;
    do {
      if ((*(int *)(lVar9 + 0x40 + *(longlong *)(lVar1 + 0x30)) == 2) &&
         (cVar2 = (**(code **)(*plVar4 + 0x20))
                            (plVar4,local_90,(longlong)iVar10 * 0x90 + *(longlong *)(lVar1 + 0x30)),
         cVar2 == '\0')) {
        uVar5 = FUN_1801a2cd0(local_40,local_88,*(undefined8 *)(lVar9 + *(longlong *)(lVar1 + 0x30))
                             );
        FUN_1801927f0(local_80,uVar5);
        if (0xf < local_28) {
          operator_delete(local_40[0]);
        }
      }
      iVar10 = iVar10 + 1;
      lVar9 = lVar9 + 0x90;
      param_1 = local_90;
    } while (iVar10 < *(int *)(lVar1 + 0x2c));
  }
  local_70 = (void *)0x0;
  lStack_68 = 0;
  local_60 = 0;
  (**(code **)(*plVar4 + 0x78))(plVar4,param_1,&local_70);
  local_98 = 0;
  pvVar7 = local_70;
  if (lStack_68 - (longlong)local_70 >> 3 != 0) {
    local_58[0] = 0;
    do {
      iVar10 = local_98;
      lVar1 = *(longlong *)(local_58[0] + (longlong)pvVar7);
      if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 10) {
        if (*(int *)(lVar1 + 0x40) == 3) {
          iVar3 = (**(code **)(*plVar4 + 0x28))();
          iVar8 = 0;
          pvVar7 = local_70;
          param_1 = local_90;
          iVar10 = local_98;
          if (0 < iVar3) {
            do {
              uVar5 = (**(code **)(*plVar4 + 0x198))(plVar4,local_90,lVar1,iVar8);
              uVar6 = FUN_1801a3c00(local_40,local_88,lVar1);
              FUN_1801a3010(uVar5,uVar6,local_80);
              if (0xf < local_28) {
                operator_delete(local_40[0]);
              }
              iVar8 = iVar8 + 1;
              pvVar7 = local_70;
              param_1 = local_90;
              plVar4 = local_78;
              iVar10 = local_98;
            } while (iVar8 < iVar3);
          }
        }
        else {
          uVar5 = (**(code **)(*plVar4 + 0xd0))(plVar4,param_1,lVar1,0);
          uVar6 = FUN_1801a3c00(local_40,local_88,lVar1);
          FUN_1801a3010(uVar5,uVar6,local_80);
          pvVar7 = local_70;
          param_1 = local_90;
          if (0xf < local_28) {
            operator_delete(local_40[0]);
            pvVar7 = local_70;
            param_1 = local_90;
          }
        }
      }
      local_98 = iVar10 + 1;
      local_58[0] = local_58[0] + 8;
    } while ((ulonglong)(longlong)local_98 < (ulonglong)(lStack_68 - (longlong)pvVar7 >> 3));
  }
  if (pvVar7 != (void *)0x0) {
    operator_delete(pvVar7);
  }
  return;
}

