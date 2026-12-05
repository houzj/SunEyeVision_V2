
ulonglong thunk_FUN_1801a32b0(longlong *param_1,undefined8 param_2,undefined8 param_3,
                             undefined8 param_4)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  ulonglong uVar4;
  longlong *plVar5;
  void *pvVar6;
  int iVar7;
  int iVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 auStack_50 [16];
  void *pvStack_40;
  longlong lStack_38;
  undefined8 uStack_30;
  
  plVar3 = (longlong *)
           (**(code **)(*param_1 + 0xb0))(param_1,auStack_50,param_3,param_4,0xfffffffffffffffe);
  lVar10 = *plVar3;
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar7 = 0;
  if (0 < *(int *)(lVar10 + 0x2c)) {
    lVar9 = 0;
    do {
      if ((*(int *)(lVar9 + 0x40 + *(longlong *)(lVar10 + 0x30)) == 2) &&
         (uVar4 = (**(code **)(*plVar3 + 0x20))
                            (plVar3,param_1,(longlong)iVar7 * 0x90 + *(longlong *)(lVar10 + 0x30)),
         (char)uVar4 == '\0')) {
        return uVar4 & 0xffffffffffffff00;
      }
      iVar7 = iVar7 + 1;
      lVar9 = lVar9 + 0x90;
    } while (iVar7 < *(int *)(lVar10 + 0x2c));
  }
  pvStack_40 = (void *)0x0;
  lStack_38 = 0;
  uStack_30 = 0;
  (**(code **)(*plVar3 + 0x78))(plVar3,param_1,&pvStack_40);
  iVar7 = 0;
  pvVar6 = pvStack_40;
  if (lStack_38 - (longlong)pvStack_40 >> 3 != 0) {
    lVar10 = 0;
    do {
      lVar9 = *(longlong *)(lVar10 + (longlong)pvVar6);
      if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4) == 10) {
        if (*(int *)(lVar9 + 0x40) == 3) {
          iVar2 = (**(code **)(*plVar3 + 0x28))();
          iVar8 = 0;
          pvVar6 = pvStack_40;
          if (0 < iVar2) {
            do {
              plVar5 = (longlong *)(**(code **)(*plVar3 + 0x198))(plVar3,param_1,lVar9);
              cVar1 = (**(code **)(*plVar5 + 0x38))(plVar5);
              if (cVar1 == '\0') goto LAB_1801a3425;
              iVar8 = iVar8 + 1;
              pvVar6 = pvStack_40;
            } while (iVar8 < iVar2);
          }
        }
        else {
          plVar5 = (longlong *)(**(code **)(*plVar3 + 0xd0))(plVar3,param_1,lVar9,0);
          cVar1 = (**(code **)(*plVar5 + 0x38))(plVar5);
          pvVar6 = pvStack_40;
          if (cVar1 == '\0') {
LAB_1801a3425:
            uVar4 = 0;
            pvVar6 = pvStack_40;
            goto LAB_1801a3430;
          }
        }
      }
      iVar7 = iVar7 + 1;
      lVar10 = lVar10 + 8;
    } while ((ulonglong)(longlong)iVar7 < (ulonglong)(lStack_38 - (longlong)pvVar6 >> 3));
  }
  uVar4 = 1;
LAB_1801a3430:
  if (pvVar6 != (void *)0x0) {
    operator_delete(pvVar6);
  }
  return uVar4;
}

