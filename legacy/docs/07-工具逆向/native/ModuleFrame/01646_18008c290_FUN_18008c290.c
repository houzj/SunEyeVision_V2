
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18008c290(float param_1,float param_2,float param_3,float param_4,float param_5,
                  float param_6,int param_7,float *param_8,float *param_9)

{
  double dVar1;
  float fVar2;
  float fVar3;
  
  if (param_7 == 1) {
    fVar2 = atan2f(param_2 - param_6,param_1 - param_5);
    *param_8 = (float)(((double)fVar2 * _DAT_18023a728) / _DAT_18023a6f8);
    param_1 = param_3;
    param_2 = param_4;
  }
  else {
    fVar2 = atan2f(param_4 - param_6,param_3 - param_5);
    *param_8 = (float)(((double)fVar2 * _DAT_18023a728) / _DAT_18023a6f8);
  }
  fVar3 = atan2f(param_2 - param_6,param_1 - param_5);
  fVar2 = DAT_18023a748;
  dVar1 = DAT_18023a730;
  *param_9 = (float)(((double)fVar3 * _DAT_18023a728) / _DAT_18023a6f8);
  if (fVar2 < *param_8) {
    *param_8 = (float)((double)*param_8 - dVar1);
  }
  if (fVar2 < *param_9) {
    *param_9 = (float)((double)*param_9 - dVar1);
  }
  return;
}

