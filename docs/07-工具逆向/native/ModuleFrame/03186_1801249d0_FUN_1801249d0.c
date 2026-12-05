
undefined8 FUN_1801249d0(undefined8 param_1,int *param_2,float *param_3)

{
  float fVar1;
  float fVar2;
  float fVar3;
  int iVar4;
  char cVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  
  if ((param_2 == (int *)0x0) || (param_3 == (float *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::SetModuleRuntimeInfo",0x7cd);
    }
    uVar7 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar4 = *param_2;
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    uVar7 = *(undefined8 *)(param_2 + 4);
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 != '\0') {
      fVar1 = param_3[2];
      fVar2 = param_3[1];
      fVar3 = *param_3;
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,1,
                    "[%s@%d] Module id=%d, AlgorithmTime=%.3fms, GetTime=%.3fms, SetTime=%.3fms",
                    "CUserModuleDelegate::SetModuleRuntimeInfo",0x7d5,iVar4,(double)fVar3,
                    (double)fVar2,(double)fVar1);
    }
    if (iVar4 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::SetModuleRuntimeInfo",0x7da);
      }
      uVar7 = 0xe0000006;
    }
    else {
      uVar7 = FUN_18008e7e0(uVar7);
      uVar7 = FUN_1800ca0d0(uVar7,iVar4,*param_3,param_3[1],param_3[2]);
    }
  }
  return uVar7;
}

