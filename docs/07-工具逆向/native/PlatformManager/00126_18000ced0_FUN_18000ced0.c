
undefined8 FUN_18000ced0(longlong *param_1,longlong param_2)

{
  uint uVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  
  if (*(uint *)(param_1 + 9) < 0x80) {
    *param_1 = *param_1 + (ulonglong)*(uint *)(param_1 + 9) * 8;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 9) + 0x4c + (longlong)param_1) = 0x80;
    *(int *)(param_1 + 9) = (int)param_1[9] + 1;
    uVar1 = *(uint *)(param_1 + 9);
    if (0x70 < uVar1) {
      while (uVar1 < 0x80) {
        *(undefined1 *)((ulonglong)uVar1 + 0x4c + (longlong)param_1) = 0;
        *(int *)(param_1 + 9) = (int)param_1[9] + 1;
        uVar1 = *(uint *)(param_1 + 9);
      }
      FUN_18000c82c(param_1,(longlong)param_1 + 0x4c);
      *(undefined4 *)(param_1 + 9) = 0;
    }
    while (*(uint *)(param_1 + 9) < 0x78) {
      *(undefined1 *)((ulonglong)*(uint *)(param_1 + 9) + 0x4c + (longlong)param_1) = 0;
      *(int *)(param_1 + 9) = (int)param_1[9] + 1;
    }
    *(undefined1 *)((longlong)param_1 + 0xc4) = *(undefined1 *)((longlong)param_1 + 7);
    *(undefined1 *)((longlong)param_1 + 0xc5) = *(undefined1 *)((longlong)param_1 + 6);
    *(undefined1 *)((longlong)param_1 + 0xc6) = *(undefined1 *)((longlong)param_1 + 5);
    *(undefined1 *)((longlong)param_1 + 199) = *(undefined1 *)((longlong)param_1 + 4);
    *(undefined1 *)(param_1 + 0x19) = *(undefined1 *)((longlong)param_1 + 3);
    *(undefined1 *)((longlong)param_1 + 0xc9) = *(undefined1 *)((longlong)param_1 + 2);
    *(undefined1 *)((longlong)param_1 + 0xca) = *(undefined1 *)((longlong)param_1 + 1);
    *(char *)((longlong)param_1 + 0xcb) = (char)*param_1;
    FUN_18000c82c(param_1,(longlong)param_1 + 0x4c);
    param_2 = param_2 - (longlong)param_1;
    lVar3 = 8;
    puVar4 = (undefined1 *)((longlong)param_1 + 0xe);
    do {
      puVar4[param_2 + -0xe] = puVar4[1];
      puVar5 = puVar4 + 8;
      lVar3 = lVar3 + -1;
      puVar5[param_2 + -0x15] = *puVar4;
      puVar5[param_2 + -0x14] = puVar4[-1];
      puVar5[param_2 + -0x13] = puVar4[-2];
      puVar5[param_2 + -0x12] = puVar4[-3];
      puVar5[param_2 + -0x11] = puVar4[-4];
      puVar5[param_2 + -0x10] = puVar4[-5];
      puVar5[param_2 + -0xf] = puVar4[-6];
      puVar4 = puVar5;
    } while (lVar3 != 0);
    uVar2 = 0;
  }
  else {
    uVar2 = 0x10;
  }
  return uVar2;
}

