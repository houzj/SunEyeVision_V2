
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800078a0(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined4 local_a0;
  undefined4 local_98;
  undefined4 local_90;
  undefined4 local_88;
  undefined1 local_78 [4];
  undefined4 local_74;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_70 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_74 = 0;
  FUN_1800080b0();
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  FUN_180006300(&local_68,"VmModule.proto",0xe);
  uVar1 = FUN_180191c90();
  lVar2 = FUN_180183970(uVar1,&local_68);
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  if (lVar2 == 0) {
    local_78[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "..\\..\\..\\public\\include\\AlgorithmPlatformProto\\VmModule.pb.cc",0x42
                         );
    local_74 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: file != NULL: ");
    FUN_180193ca0(local_78,uVar1);
    FUN_180193c40(local_48);
  }
  DAT_1802b2150 = *(undefined8 *)(lVar2 + 0x50);
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20f0 = FUN_18019a010(DAT_1802b2150,DAT_1802b2090,&DAT_18021b2a0,0x10);
  DAT_1802b2138 = *(longlong *)(lVar2 + 0x50) + 0xa8;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x30;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2128 = FUN_18019a010(DAT_1802b2138,DAT_1802b2078,&DAT_18021b688,0x10);
  DAT_1802b20d8 = *(longlong *)(lVar2 + 0x50) + 0x150;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2110 = FUN_18019a010(DAT_1802b20d8,DAT_1802b2168,&DAT_18021b678,0x10);
  DAT_1802b2100 = *(longlong *)(lVar2 + 0x50) + 0x1f8;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20e8 = FUN_18019a010(DAT_1802b2100,DAT_1802b2160,&DAT_18021a430,0x10);
  DAT_1802b20b0 = *(longlong *)(lVar2 + 0x50) + 0x2a0;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x88;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20d0 = FUN_18019a010(DAT_1802b20b0,DAT_1802b2088,&DAT_18021b698,0x10);
  DAT_1802b20c8 = *(longlong *)(lVar2 + 0x50) + 0x348;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2140 = FUN_18019a010(DAT_1802b20c8,DAT_1802b2070,&DAT_18021a988,0x10);
  DAT_1802b2108 = *(longlong *)(lVar2 + 0x50) + 0x3f0;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x60;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2130 = FUN_18019a010(DAT_1802b2108,DAT_1802b2080,&DAT_18021b1c0,0x10);
  DAT_1802b2120 = *(longlong *)(lVar2 + 0x50) + 0x498;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x38;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20c0 = FUN_18019a010(DAT_1802b2120,DAT_1802b2158,&DAT_18021b4f0,0x10);
  DAT_1802b2148 = *(longlong *)(lVar2 + 0x50) + 0x540;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x30;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20a0 = FUN_18019a010(DAT_1802b2148,DAT_1802b2098,&DAT_18021b1b8,0x10);
  DAT_1802b20b8 = *(longlong *)(lVar2 + 0x50) + 0x5e8;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x30;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b20a8 = FUN_18019a010(DAT_1802b20b8,DAT_1802b2068,&DAT_18021b028,0x10);
  _DAT_1802b20f8 = *(longlong *)(lVar2 + 0x60);
  _DAT_1802b2118 = *(longlong *)(lVar2 + 0x60) + 0x38;
  return;
}

