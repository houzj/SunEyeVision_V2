
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18008bec0(float param_1,float param_2,float param_3,float param_4,float param_5,int param_6
                  ,int param_7,float *param_8,float *param_9)

{
  double dVar1;
  double dVar2;
  double dVar3;
  double dVar4;
  double dVar5;
  double dVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  
  dVar5 = (double)((param_4 - param_2) / (param_3 - param_1));
  if (param_3 == param_1) {
    fVar7 = (param_2 + param_4) * DAT_18023a6a8;
    dVar5 = sqrt((double)(param_5 * param_5) -
                 (double)((param_2 - param_4) * (param_2 - param_4)) * _DAT_18023a6c8);
    fVar8 = (float)((double)param_3 + dVar5);
    fVar9 = fVar7;
    fVar10 = (float)((double)param_1 - dVar5);
  }
  else if (dVar5 == 0.0) {
    fVar8 = (param_1 + param_3) * DAT_18023a6a8;
    dVar5 = sqrt((double)(param_5 * param_5) -
                 (double)((param_1 - param_3) * (param_1 - param_3)) * _DAT_18023a6c8);
    fVar7 = (float)((double)param_2 - dVar5);
    fVar9 = (float)((double)param_4 + dVar5);
    fVar10 = fVar8;
  }
  else {
    fVar9 = param_1 + param_3;
    dVar4 = (double)fVar9 * DAT_18023a6d0;
    dVar3 = (double)(param_2 + param_4) * DAT_18023a6d0;
    dVar5 = DAT_18023a780 / dVar5;
    dVar2 = dVar5 * dVar5 + DAT_18023a6d8;
    dVar6 = (double)fVar9 * dVar5 * dVar5;
    dVar1 = dVar4 * _DAT_18023a790 - dVar6;
    dVar6 = sqrt(dVar1 * dVar1 -
                 dVar2 * _DAT_18023a700 *
                 (((double)fVar9 * dVar6 * _DAT_18023a6c8 + dVar4 * dVar4) -
                 ((double)(param_5 * param_5) -
                 ((dVar3 - (double)param_2) * (dVar3 - (double)param_2) +
                 (dVar4 - (double)param_1) * (dVar4 - (double)param_1)))));
    dVar2 = dVar2 * DAT_18023a6f0;
    fVar10 = (float)((dVar6 - dVar1) / dVar2);
    fVar8 = (float)((dVar1 * DAT_18023a780 - dVar6) / dVar2);
    fVar7 = (float)(((double)fVar10 * dVar5 - dVar4 * dVar5) + dVar3);
    fVar9 = (float)(((double)fVar8 * dVar5 - dVar4 * dVar5) + dVar3);
  }
  if ((param_1 < param_3) || (param_3 < param_1)) {
    if (param_4 <= param_2) {
      if (param_2 <= param_4) {
        return;
      }
      goto LAB_18008c1ae;
    }
    if (param_6 == 1) goto LAB_18008c20b;
LAB_18008c1b8:
    if (param_7 == 1) {
      *param_8 = fVar8;
      *param_9 = fVar9;
      return;
    }
  }
  else {
    if (param_2 < param_4) {
LAB_18008c1ae:
      if (param_6 == 1) goto LAB_18008c1b8;
    }
    else {
      if (param_2 <= param_4) {
        return;
      }
      if (param_6 != 1) {
        if (param_7 == 1) goto LAB_18008c21d;
        goto LAB_18008c242;
      }
    }
LAB_18008c20b:
    if (param_7 != 1) {
LAB_18008c21d:
      *param_8 = fVar8;
      *param_9 = fVar9;
      return;
    }
  }
LAB_18008c242:
  *param_8 = fVar10;
  *param_9 = fVar7;
  return;
}

