
void FUN_1806ed310(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  undefined1 *puVar2;
  longlong lVar3;
  longlong *plVar4;
  ulonglong uVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  
  uVar5 = 0;
  uVar6 = 0;
  if (*(longlong *)(param_3 + 0x50) != param_1[1]) {
    FUN_1806ebf50(param_1[1],param_3,&UNK_180768ce0,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(param_1[1],param_3,&UNK_180768ce0,&UNK_180768978,uVar6);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_1806ec040(param_1[1],param_3,&UNK_180768ce0,9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    plVar4 = (longlong *)func_0x0001806e6320(param_1,param_3);
    lVar3 = *(longlong *)(param_3 + 0x58);
    lVar1 = *plVar4;
    if ((lVar3 != 0) &&
       (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                (longlong)(int)((lVar3 - *(longlong *)(*(longlong *)(lVar3 + 0x10) + 0x40)) / 0x30)
                * 4) != *(int *)(param_3 + 0x38))) {
      (**(code **)(*param_1 + 0x40))(param_1,param_2);
      plVar4 = (longlong *)FUN_1806e6730(param_1,param_2,param_3);
      *plVar4 = lVar1;
    }
    lVar3 = (longlong)(int)param_1[7];
    if ((int)param_1[7] != -1) {
      if ((int)param_1[6] == -1) {
        if ((*(byte *)(lVar3 + param_2) & 1) == 0) {
          uVar5 = *(ulonglong *)(lVar3 + param_2) & 0xfffffffffffffffe;
        }
        else {
          uVar5 = *(ulonglong *)((*(ulonglong *)(lVar3 + param_2) & 0xfffffffffffffffe) + 8);
        }
      }
      else {
        uVar5 = *(ulonglong *)(lVar3 + param_2);
      }
    }
    plVar4 = (longlong *)FUN_1806e6730(param_1,param_2,param_3);
    lVar3 = *plVar4;
    if (lVar3 == lVar1) {
      uVar7 = 0xfffffffffffffffe;
      if (param_4 == 0) {
        puVar2 = (undefined1 *)func_0x000180745d1e(0x20);
        if (puVar2 != (undefined1 *)0x0) {
          *(undefined8 *)(puVar2 + 0x18) = 0xf;
          *(undefined8 *)(puVar2 + 0x10) = 0;
          *puVar2 = 0;
        }
        *plVar4 = (longlong)puVar2;
      }
      else {
        puVar2 = (undefined1 *)func_0x000180745d1e(0x20);
        if (puVar2 == (undefined1 *)0x0) {
          puVar2 = (undefined1 *)0x0;
        }
        else {
          *(undefined8 *)(puVar2 + 0x18) = 0xf;
          *(undefined8 *)(puVar2 + 0x10) = 0;
          *puVar2 = 0;
          FUN_180577f30(puVar2,param_4,0,0xffffffffffffffff,uVar7);
        }
        *plVar4 = (longlong)puVar2;
      }
      if (uVar5 != 0) {
        func_0x0001806b9d60(uVar5,*plVar4);
      }
      return;
    }
    if (lVar3 == param_4) {
      return;
    }
  }
  else {
    lVar3 = FUN_180731f10(*(int *)((longlong)param_1 + 0x34) + param_2,
                          *(undefined4 *)(param_3 + 0x38),*(undefined1 *)(param_3 + 0x3c),param_3);
  }
  FUN_180577f30(lVar3,param_4,0,0xffffffffffffffff);
  return;
}

