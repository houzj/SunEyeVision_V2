
void FUN_1805a2b80(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  
  puVar1 = (undefined8 *)*param_1;
  puVar2 = (undefined8 *)*param_2;
  puVar3 = (undefined8 *)*puVar1;
  puVar5 = (undefined8 *)*puVar2;
  while( true ) {
    if (puVar3 == puVar1) {
      if (puVar5 != puVar2) {
        FUN_1805a28a0(param_1,puVar1,param_2,puVar5,puVar2,param_2[1]);
      }
      return;
    }
    if (puVar5 == puVar2) break;
    if (*(int *)(puVar5 + 2) < *(int *)(puVar3 + 2)) {
      puVar4 = (undefined8 *)*puVar5;
      FUN_1805a28a0(param_1,puVar3,param_2,puVar5,puVar4,1);
      puVar5 = puVar4;
    }
    else {
      puVar3 = (undefined8 *)*puVar3;
    }
  }
  return;
}

