
undefined8 * FUN_1805b15a0(undefined8 param_1,undefined8 *param_2,int param_3,longlong *param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined4 uVar6;
  
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180577de0(param_2,&UNK_1807c90ad,0,param_4,0,0xfffffffffffffffe);
  uVar6 = 1;
  puVar2 = (undefined8 *)*param_4;
  puVar3 = (undefined8 *)*puVar2;
  do {
    if (puVar3 == puVar2) {
      return param_2;
    }
    for (puVar5 = *(undefined8 **)puVar3[8]; puVar5 != (undefined8 *)puVar3[8];
        puVar5 = (undefined8 *)*puVar5) {
      if ((param_3 == *(int *)(puVar5 + 2)) && (*(int *)((longlong)puVar5 + 0x14) == 6)) {
        if (param_2 != puVar5 + 3) {
          FUN_180577f30(param_2,puVar5 + 3,0,0xffffffffffffffff,uVar6);
        }
        break;
      }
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
        puVar4 = (undefined8 *)puVar3[1];
        puVar5 = puVar3;
        while ((puVar3 = puVar4, cVar1 == '\0' && (puVar5 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar4 = (undefined8 *)puVar3[1];
          puVar5 = puVar3;
        }
      }
    }
  } while( true );
}

