
undefined8 *
FUN_1800924c0(longlong *param_1,undefined8 *param_2,undefined8 param_3,ulonglong *param_4,
             undefined8 param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  bool bVar5;
  undefined1 local_res8 [8];
  
  puVar3 = (undefined8 *)*param_1;
  bVar5 = true;
  puVar4 = puVar3;
  if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
    puVar2 = (undefined8 *)puVar3[1];
    do {
      puVar4 = puVar2;
      bVar5 = *param_4 < (ulonglong)puVar4[4];
      if (bVar5) {
        puVar2 = (undefined8 *)*puVar4;
      }
      else {
        puVar2 = (undefined8 *)puVar4[2];
      }
    } while (*(char *)((longlong)puVar2 + 0x19) == '\0');
  }
  if (bVar5) {
    if (puVar4 == (undefined8 *)*puVar3) {
      puVar3 = (undefined8 *)FUN_180085b00(param_1,local_res8,1);
      *param_2 = *puVar3;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar3 = (undefined8 *)*puVar4;
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
        puVar2 = (undefined8 *)puVar3[2];
        while (puVar4 = puVar3, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar2[2] + 0x19);
          puVar3 = puVar2;
          puVar2 = (undefined8 *)puVar2[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar3 = (undefined8 *)puVar4[1];
        while ((puVar2 = puVar3, cVar1 == '\0' && (puVar4 == (undefined8 *)*puVar2))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar3 = (undefined8 *)puVar2[1];
          puVar4 = puVar2;
        }
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          puVar4 = puVar2;
        }
      }
    }
    else {
      puVar4 = (undefined8 *)puVar4[2];
    }
  }
  if ((ulonglong)puVar4[4] < *param_4) {
    puVar3 = (undefined8 *)FUN_180085b00(param_1,local_res8);
    *param_2 = *puVar3;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_1800733a0(param_1,param_5);
    *param_2 = puVar4;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

