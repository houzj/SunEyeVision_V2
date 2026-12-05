
undefined8 FUN_18000c73c(longlong *param_1,longlong param_2)

{
  uint uVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  
  uVar1 = *(uint *)(param_1 + 5);
  if (uVar1 < 0x40) {
    *param_1 = *param_1 + (ulonglong)(uVar1 << 3);
    *(undefined1 *)((ulonglong)uVar1 + 0x2c + (longlong)param_1) = 0x80;
    *(int *)(param_1 + 5) = (int)param_1[5] + 1;
    uVar1 = *(uint *)(param_1 + 5);
    if (0x38 < uVar1) {
      while (uVar1 < 0x40) {
        *(undefined1 *)((ulonglong)uVar1 + 0x2c + (longlong)param_1) = 0;
        *(int *)(param_1 + 5) = (int)param_1[5] + 1;
        uVar1 = *(uint *)(param_1 + 5);
      }
      FUN_18000ac4c(param_1,(longlong)param_1 + 0x2c);
      *(undefined4 *)(param_1 + 5) = 0;
    }
    while (*(uint *)(param_1 + 5) < 0x38) {
      *(undefined1 *)((ulonglong)*(uint *)(param_1 + 5) + 0x2c + (longlong)param_1) = 0;
      *(int *)(param_1 + 5) = (int)param_1[5] + 1;
    }
    *(undefined1 *)((longlong)param_1 + 100) = *(undefined1 *)((longlong)param_1 + 7);
    *(undefined1 *)((longlong)param_1 + 0x65) = *(undefined1 *)((longlong)param_1 + 6);
    *(undefined1 *)((longlong)param_1 + 0x66) = *(undefined1 *)((longlong)param_1 + 5);
    *(undefined1 *)((longlong)param_1 + 0x67) = *(undefined1 *)((longlong)param_1 + 4);
    *(undefined1 *)(param_1 + 0xd) = *(undefined1 *)((longlong)param_1 + 3);
    *(undefined1 *)((longlong)param_1 + 0x69) = *(undefined1 *)((longlong)param_1 + 2);
    *(undefined1 *)((longlong)param_1 + 0x6a) = *(undefined1 *)((longlong)param_1 + 1);
    *(char *)((longlong)param_1 + 0x6b) = (char)*param_1;
    FUN_18000ac4c(param_1,(longlong)param_1 + 0x2c);
    param_2 = param_2 - (longlong)param_1;
    lVar3 = 8;
    puVar4 = (undefined1 *)((longlong)param_1 + 10);
    do {
      puVar4[param_2 + -10] = puVar4[1];
      puVar5 = puVar4 + 4;
      lVar3 = lVar3 + -1;
      puVar5[param_2 + -0xd] = *puVar4;
      puVar5[param_2 + -0xc] = puVar4[-1];
      puVar5[param_2 + -0xb] = puVar4[-2];
      puVar4 = puVar5;
    } while (lVar3 != 0);
    uVar2 = 0;
  }
  else {
    uVar2 = 0x10;
  }
  return uVar2;
}

