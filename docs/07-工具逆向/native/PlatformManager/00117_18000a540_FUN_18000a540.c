
undefined8 FUN_18000a540(longlong *param_1,longlong param_2)

{
  uint uVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined4 auStackX_8 [2];
  
  uVar1 = *(uint *)(param_1 + 3);
  if (uVar1 < 0x40) {
    *param_1 = *param_1 + (ulonglong)(uVar1 << 3);
    *(undefined1 *)((ulonglong)uVar1 + 0x1c + (longlong)param_1) = 0x80;
    *(int *)(param_1 + 3) = (int)param_1[3] + 1;
    uVar1 = *(uint *)(param_1 + 3);
    if (0x38 < uVar1) {
      while (uVar1 < 0x40) {
        *(undefined1 *)((ulonglong)uVar1 + 0x1c + (longlong)param_1) = 0;
        *(int *)(param_1 + 3) = (int)param_1[3] + 1;
        uVar1 = *(uint *)(param_1 + 3);
      }
      FUN_180009aa4(param_1,(longlong)param_1 + 0x1c);
      *(undefined4 *)(param_1 + 3) = 0;
    }
    while (*(uint *)(param_1 + 3) < 0x38) {
      *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x1c + (longlong)param_1) = 0;
      *(int *)(param_1 + 3) = (int)param_1[3] + 1;
    }
    *(undefined1 *)((longlong)param_1 + 0x5b) = *(undefined1 *)((longlong)param_1 + 7);
    *(undefined1 *)((longlong)param_1 + 0x5a) = *(undefined1 *)((longlong)param_1 + 6);
    *(undefined1 *)((longlong)param_1 + 0x59) = *(undefined1 *)((longlong)param_1 + 5);
    *(undefined1 *)(param_1 + 0xb) = *(undefined1 *)((longlong)param_1 + 4);
    *(undefined1 *)((longlong)param_1 + 0x57) = *(undefined1 *)((longlong)param_1 + 3);
    *(undefined1 *)((longlong)param_1 + 0x56) = *(undefined1 *)((longlong)param_1 + 2);
    *(undefined1 *)((longlong)param_1 + 0x55) = *(undefined1 *)((longlong)param_1 + 1);
    *(char *)((longlong)param_1 + 0x54) = (char)*param_1;
    FUN_180009aa4(param_1,(longlong)param_1 + 0x1c);
    param_1 = param_1 + 1;
    lVar3 = 4;
    do {
      auStackX_8[0] = (undefined4)*param_1;
      FUN_1800182c0(param_2,auStackX_8,4);
      param_2 = param_2 + 4;
      param_1 = (longlong *)((longlong)param_1 + 4);
      lVar3 = lVar3 + -1;
    } while (lVar3 != 0);
    uVar2 = 0;
  }
  else {
    uVar2 = 0x10;
  }
  return uVar2;
}

