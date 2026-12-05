
undefined8 *
FUN_1801cbf50(longlong *param_1,undefined8 *param_2,char param_3,ulonglong *param_4,void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  bool bVar5;
  undefined8 *puVar6;
  undefined1 local_10 [8];
  
  puVar4 = (undefined8 *)*param_1;
  bVar5 = true;
  puVar6 = puVar4;
  if (*(char *)((longlong)puVar4[1] + 0x19) == '\0') {
    puVar3 = (undefined8 *)puVar4[1];
    do {
      puVar6 = puVar3;
      if (param_3 == '\0') {
        bVar5 = *param_4 < (ulonglong)puVar6[4];
      }
      else {
        bVar5 = *param_4 <= (ulonglong)puVar6[4];
      }
      if (bVar5 == false) {
        puVar3 = (undefined8 *)puVar6[2];
      }
      else {
        puVar3 = (undefined8 *)*puVar6;
      }
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  puVar3 = puVar6;
  if (bVar5 != false) {
    if (puVar6 == (undefined8 *)*puVar4) {
      puVar4 = (undefined8 *)
               FUN_1801cb620(param_1,local_10,1,puVar6,param_4,param_5,0xfffffffffffffffe);
      *param_2 = *puVar4;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar3 = (undefined8 *)*puVar6;
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
        puVar4 = (undefined8 *)puVar3[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar4[2] + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)puVar4[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar4 = (undefined8 *)puVar6[1];
        puVar3 = puVar6;
        while ((puVar2 = puVar4, cVar1 == '\0' && (puVar3 == (undefined8 *)*puVar2))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          puVar3 = puVar2;
        }
      }
    }
    else {
      puVar3 = (undefined8 *)puVar6[2];
    }
  }
  if ((ulonglong)puVar3[4] < *param_4) {
    puVar4 = (undefined8 *)
             FUN_1801cb620(param_1,local_10,bVar5,puVar6,param_4,param_5,0xfffffffffffffffe);
    *param_2 = *puVar4;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (*(void **)((longlong)param_5 + 0x28) != (void *)0x0) {
      operator_delete(*(void **)((longlong)param_5 + 0x28));
      *(undefined8 *)((longlong)param_5 + 0x28) = 0;
      *(undefined8 *)((longlong)param_5 + 0x30) = 0;
      *(undefined8 *)((longlong)param_5 + 0x38) = 0;
    }
    operator_delete(param_5);
    *param_2 = puVar3;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

