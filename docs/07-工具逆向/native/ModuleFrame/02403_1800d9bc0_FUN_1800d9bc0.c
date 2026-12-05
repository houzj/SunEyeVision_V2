
undefined8 FUN_1800d9bc0(longlong *param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  int *piVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined1 local_28 [16];
  undefined1 local_18 [16];
  
  FUN_180070280(param_2);
  puVar2 = (undefined8 *)*param_1;
  puVar3 = (undefined8 *)*puVar2;
  while (puVar3 != puVar2) {
    piVar4 = (int *)puVar3[8];
    if (*piVar4 == 3) {
      if (piVar4[1] == 3) {
        FUN_180071bb0(param_2,local_28,0,piVar4 + 2,DAT_1802b2205);
      }
      FUN_180071bb0(param_2,local_18,0,piVar4 + 0x23,DAT_1802b2205);
    }
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar5 + 0x19);
        puVar3 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar5 + 0x19);
          puVar3 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar6 = (undefined8 *)puVar3[1];
        puVar5 = puVar3;
        while ((puVar3 = puVar6, cVar1 == '\0' && (puVar5 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar6 = (undefined8 *)puVar3[1];
          puVar5 = puVar3;
        }
      }
    }
  }
  return 0;
}

