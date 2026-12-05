
undefined8 FUN_18000ab5c(longlong *param_1,longlong param_2)

{
  uint uVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  
  uVar1 = *(uint *)((longlong)param_1 + 0x1c);
  if (uVar1 < 0x40) {
    *param_1 = *param_1 + (ulonglong)(uVar1 << 3);
    *(undefined1 *)((ulonglong)uVar1 + 0x20 + (longlong)param_1) = 0x80;
    *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
    uVar1 = *(uint *)((longlong)param_1 + 0x1c);
    if (0x38 < uVar1) {
      while (uVar1 < 0x40) {
        *(undefined1 *)((ulonglong)uVar1 + 0x20 + (longlong)param_1) = 0;
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
        uVar1 = *(uint *)((longlong)param_1 + 0x1c);
      }
      FUN_18000a638(param_1,param_1 + 4);
      *(undefined4 *)((longlong)param_1 + 0x1c) = 0;
    }
    while (*(uint *)((longlong)param_1 + 0x1c) < 0x38) {
      *(undefined1 *)((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x20 + (longlong)param_1) = 0
      ;
      *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
    }
    *(undefined1 *)(param_1 + 0xb) = *(undefined1 *)((longlong)param_1 + 7);
    *(undefined1 *)((longlong)param_1 + 0x59) = *(undefined1 *)((longlong)param_1 + 6);
    *(undefined1 *)((longlong)param_1 + 0x5a) = *(undefined1 *)((longlong)param_1 + 5);
    *(undefined1 *)((longlong)param_1 + 0x5b) = *(undefined1 *)((longlong)param_1 + 4);
    *(undefined1 *)((longlong)param_1 + 0x5c) = *(undefined1 *)((longlong)param_1 + 3);
    *(undefined1 *)((longlong)param_1 + 0x5d) = *(undefined1 *)((longlong)param_1 + 2);
    *(undefined1 *)((longlong)param_1 + 0x5e) = *(undefined1 *)((longlong)param_1 + 1);
    *(char *)((longlong)param_1 + 0x5f) = (char)*param_1;
    FUN_18000a638(param_1,param_1 + 4);
    param_2 = param_2 - (longlong)param_1;
    lVar3 = 5;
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

