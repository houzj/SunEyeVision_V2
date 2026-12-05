
undefined8 * FUN_180645720(undefined8 *param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  bool bVar4;
  
  *param_2 = 0;
  param_2[1] = 0;
  lVar1 = param_1[1];
  uVar2 = *param_1;
  if ((lVar1 != 0) && (iVar3 = *(int *)(lVar1 + 8), iVar3 != 0)) {
    while( true ) {
      LOCK();
      bVar4 = iVar3 == *(int *)(lVar1 + 8);
      if (bVar4) {
        *(int *)(lVar1 + 8) = iVar3 + 1;
      }
      UNLOCK();
      if (bVar4) break;
      iVar3 = *(int *)(lVar1 + 8);
      if (iVar3 == 0) {
        return param_2;
      }
    }
    FUN_180583d90(param_2,uVar2);
  }
  return param_2;
}

