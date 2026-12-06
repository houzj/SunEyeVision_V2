
int FUN_180738a90(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  int iVar6;
  
  iVar2 = 0;
  iVar6 = 0;
  if (param_1 != 0) {
    if (*(int *)(param_1 + 0x70) == 1) {
      iVar2 = func_0x000180738c00();
    }
    if (param_2 == 0) {
      param_2 = *(longlong *)(param_1 + 0x10160);
    }
    lVar4 = FUN_18073b920(param_1,*(undefined8 *)(param_1 + 0x58));
    if (iVar2 == 0) {
      for (puVar1 = *(undefined8 **)(param_1 + 0x60); puVar1 != (undefined8 *)0x0;
          puVar1 = (undefined8 *)*puVar1) {
        if (((iVar2 == 0) && (*(int *)((longlong)puVar1 + 0xc) != 0)) &&
           (iVar3 = (**(code **)(param_1 + 0x10))
                              (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),
                               (longlong)puVar1 + 0x14), iVar3 != *(int *)((longlong)puVar1 + 0xc)))
        {
          iVar2 = -1;
        }
        iVar6 = iVar6 + *(int *)((longlong)puVar1 + 0xc);
      }
    }
    FUN_180738310(param_1 + 0x60);
    if ((0xfffffffe < (ulonglong)(lVar4 - *(longlong *)(param_1 + 0x10150))) ||
       (0xffff < *(ulonglong *)(param_1 + 0x10158))) {
      uVar5 = FUN_18073b920(param_1,*(undefined8 *)(param_1 + 0x58));
      FUN_180737f40(param_1,iVar6,lVar4);
      FUN_180737ec0(param_1,uVar5);
    }
    if ((iVar2 == 0) && (iVar2 = FUN_180737ab0(param_1,iVar6,lVar4), iVar2 == 0)) {
      iVar2 = FUN_180737bd0(param_1,param_2);
    }
    iVar6 = (**(code **)(param_1 + 0x28))
                      (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58));
    if ((iVar6 != 0) && (iVar2 == 0)) {
      iVar2 = -1;
    }
    if (*(longlong *)(param_1 + 0x10160) != 0) {
      free();
    }
    free(param_1);
    return iVar2;
  }
  return -0x66;
}

