
undefined8
FUN_1801db320(longlong *param_1,int param_2,int param_3,undefined1 param_4,undefined8 param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar5 = puVar2;
  puVar4 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar4 + 4) < param_2) {
      puVar3 = (undefined8 *)puVar4[2];
      puVar4 = puVar5;
    }
    else {
      puVar3 = (undefined8 *)*puVar4;
    }
    puVar5 = puVar4;
    puVar4 = puVar3;
    cVar1 = *(char *)((longlong)puVar3 + 0x19);
  }
  if (puVar5 != puVar2) {
    do {
      if (param_3 <= *(int *)(puVar5 + 4)) {
        return param_5;
      }
      param_5 = FUN_1801da720(puVar5 + 5,*(int *)(puVar5 + 4),param_4,param_5);
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar2 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
          cVar1 = *(char *)((longlong)*puVar2 + 0x19);
          puVar5 = puVar2;
          puVar2 = (undefined8 *)*puVar2;
          while (cVar1 == '\0') {
            cVar1 = *(char *)((longlong)*puVar2 + 0x19);
            puVar5 = puVar2;
            puVar2 = (undefined8 *)*puVar2;
          }
        }
        else {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar4 = (undefined8 *)puVar5[1];
          puVar2 = puVar5;
          while ((puVar5 = puVar4, cVar1 == '\0' && (puVar2 == (undefined8 *)puVar5[2]))) {
            cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
            puVar4 = (undefined8 *)puVar5[1];
            puVar2 = puVar5;
          }
        }
      }
    } while (puVar5 != (undefined8 *)*param_1);
  }
  return param_5;
}

