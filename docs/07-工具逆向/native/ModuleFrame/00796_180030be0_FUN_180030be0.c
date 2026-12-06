
void FUN_180030be0(undefined4 *param_1,char *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 *puVar3;
  char *pcVar4;
  longlong lVar5;
  void *local_20 [3];
  longlong lVar6;
  
  lVar5 = -1;
  do {
    lVar6 = lVar5;
    lVar5 = lVar6 + 1;
  } while (param_2[lVar5] != '\0');
  if (lVar5 == 0) {
    *param_1 = 0;
    *(undefined8 *)(param_1 + 6) = *(undefined8 *)(param_1 + 4);
    *(undefined8 *)(param_1 + 0xc) = *(undefined8 *)(param_1 + 10);
  }
  else {
    *param_1 = 3;
    puVar3 = (undefined8 *)FUN_180030de0(local_20,lVar6 + 2,param_3,param_4,0xfffffffffffffffe);
    puVar1 = (undefined8 *)(param_1 + 4);
    if (puVar1 != puVar3) {
      if ((void *)*puVar1 != (void *)0x0) {
        operator_delete((void *)*puVar1);
        *puVar1 = 0;
        *(undefined8 *)(param_1 + 6) = 0;
        *(undefined8 *)(param_1 + 8) = 0;
      }
      *puVar1 = *puVar3;
      *(undefined8 *)(param_1 + 6) = puVar3[1];
      *(undefined8 *)(param_1 + 8) = puVar3[2];
      *puVar3 = 0;
      puVar3[1] = 0;
      puVar3[2] = 0;
    }
    if (local_20[0] != (void *)0x0) {
      operator_delete(local_20[0]);
    }
    pcVar4 = (char *)*puVar1;
    do {
      cVar2 = *param_2;
      *pcVar4 = cVar2;
      param_2 = param_2 + 1;
      pcVar4 = pcVar4 + 1;
    } while (cVar2 != '\0');
    *(undefined8 *)(param_1 + 0xc) = *(undefined8 *)(param_1 + 10);
  }
  return;
}

