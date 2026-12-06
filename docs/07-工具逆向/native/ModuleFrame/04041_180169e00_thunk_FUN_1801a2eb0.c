
void thunk_FUN_1801a2eb0(longlong *param_1)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  void *pvVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  void *pvStack_40;
  longlong lStack_38;
  undefined8 uStack_30;
  
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xa8))();
  plVar4 = (longlong *)(**(code **)(*plVar3 + 0x10))(plVar3,param_1);
  if (*plVar4 != 0) {
    FUN_1801a50f0(plVar4);
  }
  pvStack_40 = (void *)0x0;
  lStack_38 = 0;
  uStack_30 = 0;
  (**(code **)(*plVar3 + 0x78))(plVar3,param_1,&pvStack_40);
  iVar7 = 0;
  pvVar5 = pvStack_40;
  if (lStack_38 - (longlong)pvStack_40 >> 3 != 0) {
    lVar8 = 0;
    do {
      lVar1 = *(longlong *)(lVar8 + (longlong)pvVar5);
      if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 10) {
        if (*(int *)(lVar1 + 0x40) == 3) {
          iVar2 = (**(code **)(*plVar3 + 0x28))();
          iVar6 = 0;
          pvVar5 = pvStack_40;
          if (0 < iVar2) {
            do {
              plVar4 = (longlong *)(**(code **)(*plVar3 + 0x1f8))(plVar3,param_1,lVar1);
              (**(code **)(*plVar4 + 0x90))(plVar4);
              iVar6 = iVar6 + 1;
              pvVar5 = pvStack_40;
            } while (iVar6 < iVar2);
          }
        }
        else {
          plVar4 = (longlong *)(**(code **)(*plVar3 + 0x130))(plVar3,param_1,lVar1,0);
          (**(code **)(*plVar4 + 0x90))(plVar4);
          pvVar5 = pvStack_40;
        }
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while ((ulonglong)(longlong)iVar7 < (ulonglong)(lStack_38 - (longlong)pvVar5 >> 3));
  }
  if (pvVar5 != (void *)0x0) {
    operator_delete(pvVar5);
  }
  return;
}

