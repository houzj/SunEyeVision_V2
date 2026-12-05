
void FUN_1800f1970(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  
  if (param_2 != param_1) {
    puVar1 = (undefined8 *)*param_2;
    puVar2 = (undefined8 *)*param_1;
    puVar3 = (undefined8 *)*puVar2;
    puVar5 = (undefined8 *)*puVar1;
    while (puVar3 != puVar2) {
      if (puVar5 == puVar1) {
        return;
      }
      if ((ulonglong)puVar5[2] < (ulonglong)puVar3[2]) {
        puVar4 = (undefined8 *)*puVar5;
        FUN_1800f1a30(param_1,puVar3,param_2,puVar5,puVar4,1);
        puVar5 = puVar4;
      }
      else {
        puVar3 = (undefined8 *)*puVar3;
      }
    }
    if (puVar5 != puVar1) {
      FUN_1800f1a30(param_1,puVar2,param_2,puVar5,puVar1,param_2[1]);
    }
  }
  return;
}

