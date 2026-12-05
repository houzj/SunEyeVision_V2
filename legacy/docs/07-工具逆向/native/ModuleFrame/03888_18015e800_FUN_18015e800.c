
int FUN_18015e800(void *param_1,longlong param_2)

{
  undefined8 *puVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  int iVar6;
  
  iVar2 = 0;
  iVar6 = 0;
  if (param_1 != (void *)0x0) {
    if (*(int *)((longlong)param_1 + 0x70) == 1) {
      iVar2 = FUN_18015e970();
    }
    if (param_2 == 0) {
      param_2 = *(longlong *)((longlong)param_1 + 0x10160);
    }
    lVar4 = FUN_180163c20(param_1,*(undefined8 *)((longlong)param_1 + 0x58));
    if (iVar2 == 0) {
      for (puVar1 = *(undefined8 **)((longlong)param_1 + 0x60); puVar1 != (undefined8 *)0x0;
          puVar1 = (undefined8 *)*puVar1) {
        if (((iVar2 == 0) && (*(int *)((longlong)puVar1 + 0xc) != 0)) &&
           (iVar3 = (**(code **)((longlong)param_1 + 0x10))
                              (*(undefined8 *)((longlong)param_1 + 0x38),
                               *(undefined8 *)((longlong)param_1 + 0x58),(longlong)puVar1 + 0x14),
           iVar3 != *(int *)((longlong)puVar1 + 0xc))) {
          iVar2 = -1;
        }
        iVar6 = iVar6 + *(int *)((longlong)puVar1 + 0xc);
      }
    }
    FUN_18015df00((longlong)param_1 + 0x60);
    if ((0xfffffffe < (ulonglong)(lVar4 - *(longlong *)((longlong)param_1 + 0x10150))) ||
       (0xffff < *(ulonglong *)((longlong)param_1 + 0x10158))) {
      uVar5 = FUN_180163c20(param_1,*(undefined8 *)((longlong)param_1 + 0x58));
      FUN_18015db30(param_1,iVar6,lVar4);
      FUN_18015dab0(param_1,uVar5);
    }
    if ((iVar2 == 0) && (iVar2 = FUN_18015d6a0(param_1,iVar6,lVar4), iVar2 == 0)) {
      iVar2 = FUN_18015d7c0(param_1,param_2);
    }
    iVar6 = (**(code **)((longlong)param_1 + 0x28))
                      (*(undefined8 *)((longlong)param_1 + 0x38),
                       *(undefined8 *)((longlong)param_1 + 0x58));
    if ((iVar6 != 0) && (iVar2 == 0)) {
      iVar2 = -1;
    }
    if (*(void **)((longlong)param_1 + 0x10160) != (void *)0x0) {
      free(*(void **)((longlong)param_1 + 0x10160));
    }
    free(param_1);
    return iVar2;
  }
  return -0x66;
}

