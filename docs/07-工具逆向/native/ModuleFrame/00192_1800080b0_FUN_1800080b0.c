
void FUN_1800080b0(void)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  void *pvVar3;
  undefined8 *puVar4;
  undefined8 in_R9;
  
  if (DAT_1802b2215 == '\0') {
    DAT_1802b2215 = '\x01';
    FUN_1801941c0(3000000,3000000,
                  "..\\..\\..\\public\\include\\AlgorithmPlatformProto\\VmModule.pb.cc",in_R9,
                  0xfffffffffffffffe);
    FUN_180185410(&DAT_18021b710,0x4fe);
    FUN_18016a840("VmModule.proto",FUN_180007d50);
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = vm::ProcedureInfo::vftable;
      puVar1[1] = 0;
      FUN_180008420(puVar1);
    }
    puVar4 = (undefined8 *)0x0;
    DAT_1802b2090 = puVar1;
    puVar2 = operator_new(0x30);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = vm::ModuleInfo::vftable;
      puVar2[1] = 0;
      FUN_180008c50(puVar2);
      puVar1 = puVar2;
    }
    DAT_1802b2078 = puVar1;
    puVar1 = operator_new(0x28);
    DAT_1802b2168 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = vm::TimeRecord::vftable;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined8 *)((longlong)puVar1 + 0x1c) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      DAT_1802b2168 = puVar1;
    }
    puVar2 = operator_new(0x28);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = vm::BytesData::vftable;
      puVar2[1] = 0;
      FUN_180003f20(puVar2);
      puVar1 = puVar2;
    }
    DAT_1802b2160 = puVar1;
    pvVar3 = operator_new(0x88);
    puVar1 = puVar4;
    if (pvVar3 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_18000a070(pvVar3);
    }
    DAT_1802b2088 = puVar1;
    puVar1 = operator_new(0x28);
    DAT_1802b2070 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = vm::ModuleRstTime::vftable;
      puVar1[1] = 0;
      puVar1[2] = 0;
      puVar1[3] = 0;
      *(undefined4 *)(puVar1 + 4) = 0;
      DAT_1802b2070 = puVar1;
    }
    puVar1 = operator_new(0x60);
    DAT_1802b2080 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = vm::ModuleResult::vftable;
      puVar1[1] = 0;
      puVar1[7] = 0;
      puVar1[8] = 0;
      puVar1[9] = 0;
      *(undefined4 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)(puVar1 + 3) = 1;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 1;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[6] = 0;
      puVar1[10] = 0;
      *(undefined4 *)(puVar1 + 0xb) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      DAT_1802b2080 = puVar1;
    }
    puVar2 = operator_new(0x38);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = vm::ModuleResultPB::vftable;
      puVar2[1] = 0;
      puVar2[3] = 0;
      puVar2[4] = 0;
      puVar2[5] = 0;
      FUN_18000c800(puVar2);
      puVar1 = puVar2;
    }
    DAT_1802b2158 = puVar1;
    puVar1 = operator_new(0x30);
    DAT_1802b2098 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = vm::ModuleResultPack::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      DAT_1802b2098 = puVar1;
    }
    puVar1 = operator_new(0x30);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = vm::ModuleCustomData::vftable;
      puVar1[1] = 0;
      FUN_18000d510(puVar1);
      puVar4 = puVar1;
    }
    DAT_1802b2068 = puVar4;
    FUN_18000b600();
    FUN_1801940c0(FUN_180007ee0);
  }
  return;
}

