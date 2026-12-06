
undefined8 VM_M_GetModuleMapping(longlong param_1,undefined4 *param_2,int param_3,int *param_4)

{
  undefined4 *puVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  int iVar6;
  undefined8 *puVar7;
  
                    /* 0x136d80  114  VM_M_GetModuleMapping */
  if ((param_1 == 0) || (param_4 == (int *)0x0)) {
    return 0xe0000001;
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  iVar6 = DAT_1802b26a8;
  *param_4 = DAT_1802b26a8;
  puVar5 = DAT_1802b26a0;
  if ((param_2 != (undefined4 *)0x0) && (iVar6 <= param_3)) {
    puVar3 = (undefined8 *)*DAT_1802b26a0;
    while (puVar3 != puVar5) {
      puVar1 = param_2 + 0x22;
      *param_2 = *(undefined4 *)(puVar3 + 4);
      param_2[1] = *(undefined4 *)(puVar3 + 5);
      param_2 = puVar1;
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        puVar4 = (undefined8 *)puVar3[2];
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          cVar2 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)((longlong)*puVar4 + 0x19);
            puVar3 = puVar4;
            puVar4 = (undefined8 *)*puVar4;
          }
        }
        else {
          cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar7 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
          while ((puVar3 = puVar7, cVar2 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
            cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
            puVar7 = (undefined8 *)puVar3[1];
            puVar4 = puVar3;
          }
        }
      }
    }
    return 0;
  }
  return 0xe0000012;
}

