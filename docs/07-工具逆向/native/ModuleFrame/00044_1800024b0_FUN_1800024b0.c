
void FUN_1800024b0(void)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  void *pvVar3;
  undefined8 *puVar4;
  undefined8 in_R9;
  
  if (DAT_1802b1fb0 == '\0') {
    DAT_1802b1fb0 = '\x01';
    FUN_1801941c0(3000000,3000000,
                  "..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",in_R9,
                  0xfffffffffffffffe);
    FUN_180185410(&DAT_18021a0f0,0x279);
    FUN_18016a840("Framework.proto",FUN_180002240);
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = framework::ParamField::vftable;
      puVar1[1] = 0;
      FUN_180002750(puVar1);
    }
    puVar4 = (undefined8 *)0x0;
    DAT_1802b1fb8 = puVar1;
    puVar1 = operator_new(0x38);
    DAT_1802b2050 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = framework::ModuleConfig::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      *(undefined4 *)(puVar1 + 6) = 0;
      DAT_1802b2050 = puVar1;
    }
    puVar1 = operator_new(0x30);
    DAT_1802b2060 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = framework::SolutionConfig::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      DAT_1802b2060 = puVar1;
    }
    puVar2 = operator_new(0x28);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = framework::SingleIoField::vftable;
      puVar2[1] = 0;
      FUN_180003f20(puVar2);
      puVar1 = puVar2;
    }
    DAT_1802b1fc0 = puVar1;
    pvVar3 = operator_new(0x58);
    puVar1 = puVar4;
    if (pvVar3 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1800045c0(pvVar3);
    }
    DAT_1802b2048 = puVar1;
    puVar2 = operator_new(0x30);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = framework::SingleRunParamBinding::vftable;
      puVar2[1] = 0;
      FUN_1800052b0(puVar2);
      puVar1 = puVar2;
    }
    DAT_1802b1fc8 = puVar1;
    puVar1 = operator_new(0x38);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = framework::RunParamBindingConfig::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      *(undefined4 *)(puVar1 + 6) = 0;
      puVar4 = puVar1;
    }
    DAT_1802b2058 = puVar4;
    FUN_1801940c0(FUN_180002360);
  }
  return;
}

