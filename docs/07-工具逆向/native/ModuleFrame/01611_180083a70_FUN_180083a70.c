
void FUN_180083a70(undefined8 param_1,float *param_2,float param_3)

{
  float *pfVar1;
  float *pfVar2;
  float fVar3;
  float local_res18 [4];
  
  local_res18[0] = param_3;
  if (*(char *)(param_2 + 0xe) != '\0') {
    fVar3 = (float)(*(longlong *)(param_2 + 4) + 1);
    if (*(longlong *)(param_2 + 4) + 1 < 0) {
      fVar3 = fVar3 + DAT_18023a760;
    }
    param_2[2] = (param_3 - param_2[2]) / fVar3 + param_2[2];
    fVar3 = *param_2;
    if (param_3 <= *param_2) {
      fVar3 = param_3;
    }
    pfVar1 = param_2 + 1;
    *param_2 = fVar3;
    pfVar2 = local_res18;
    if (param_3 < *pfVar1 || param_3 == *pfVar1) {
      pfVar2 = pfVar1;
    }
    *pfVar1 = *pfVar2;
    fVar3 = param_2[6];
    param_2[6] = (float)((int)fVar3 + 1);
    *(float *)(*(longlong *)(param_2 + 8) + (longlong)(int)fVar3 * 4) = param_3;
    if (1999 < (int)param_2[6]) {
      param_2[6] = 0.0;
      *(undefined1 *)((longlong)param_2 + 0x39) = 1;
    }
    *(longlong *)(param_2 + 4) = *(longlong *)(param_2 + 4) + 1;
    return;
  }
  *(undefined1 *)(param_2 + 0xe) = 1;
  return;
}

