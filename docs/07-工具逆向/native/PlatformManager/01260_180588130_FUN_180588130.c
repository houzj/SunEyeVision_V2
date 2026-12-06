
void FUN_180588130(longlong *param_1,uint *param_2,undefined8 *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  ulonglong uVar6;
  
  puVar2 = (undefined8 *)*param_1;
  uVar4 = param_3[1];
  if (uVar4 < *param_2) {
    uVar6 = *param_2 - uVar4;
    lVar5 = puVar2[2];
    uVar4 = uVar6 + lVar5 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    cVar1 = (char)param_2[1];
    lVar5 = puVar2[1] + lVar5;
    if (param_2[2] == 2) {
      func_0x000180746610(lVar5,(int)cVar1,uVar6);
      memmove(uVar6 + lVar5,*param_3,param_3[1]);
    }
    else {
      if (param_2[2] == 3) {
        uVar4 = uVar6 >> 1;
        func_0x000180746610(lVar5,(int)cVar1,uVar4);
        lVar3 = param_3[1];
        lVar5 = lVar5 + uVar4;
        memmove(lVar5,*param_3,lVar3);
        uVar6 = uVar6 - uVar4;
      }
      else {
        lVar3 = param_3[1];
        memmove(lVar5,*param_3,lVar3);
      }
      func_0x000180746610(lVar3 + lVar5,(int)cVar1,uVar6);
    }
  }
  else {
    lVar5 = puVar2[2];
    uVar4 = lVar5 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    memmove(puVar2[1] + lVar5,*param_3,param_3[1]);
  }
  return;
}

