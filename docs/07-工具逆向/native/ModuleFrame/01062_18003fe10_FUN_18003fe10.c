
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18003fe10(void)

{
  int iVar1;
  undefined8 in_R9;
  
  DAT_1802b22d0 = 0;
  DAT_1802b22d8 = 0;
  DAT_1802b22e0 = 0;
  DAT_1802b22e8 = 0;
  _DAT_1802b22f0 = 0;
  DAT_1802b2310 = 0xf;
  _DAT_1802b2308 = 0;
  DAT_1802b22f8._0_1_ = 0;
  FUN_180006300(&DAT_1802b22f8,&DAT_18021cf35,0,in_R9,0xfffffffffffffffe);
  _DAT_1802b2318 = 0;
  iVar1 = _Mtx_init(&DAT_1802b2320);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  DAT_1802b2328 = 0;
  FUN_180040010(&DAT_1802b2330);
  DAT_1802b26a0 = 0;
  _DAT_1802b26a8 = 0;
  DAT_1802b26a0 = FUN_1800704c0();
  _DAT_1802b26b0 = 0;
  uRam00000001802b26b8 = 0;
  _DAT_1802b26c0 = 0;
  LOCK();
  DAT_1802b26c8 = 0;
  UNLOCK();
  DAT_1802b26d0 = 0;
  DAT_1802b26d8 = 0;
  DAT_1802b26e0 = 0;
  DAT_1802b26e8 = 0;
  _DAT_1802b26f0 = 0;
  FUN_180040010(&DAT_1802b26f8);
  DAT_1802b2750 = 0;
  DAT_1802b2758 = 0;
  DAT_1802b2760 = 0;
  DAT_1802b2768 = 0;
  _DAT_1802b2770 = 0;
  FUN_180040010(&DAT_1802b2778);
  DAT_1802b27d0 = 0;
  _DAT_1802b27d8 = 0;
  DAT_1802b27d0 = FUN_180020380();
  _DAT_1802b27e0 = framework::SolutionConfig::vftable;
  _DAT_1802b27e8 = 0;
  _DAT_1802b27f8 = 0;
  _DAT_1802b2800 = 0;
  _DAT_1802b2808 = 0;
  _DAT_1802b27f0 = 0;
  LOCK();
  DAT_1802b2810 = 0;
  UNLOCK();
  DAT_1802b2818 = 0;
  DAT_1802b2820 = 0;
  DAT_1802b2828 = 0;
  FUN_180040010(&DAT_1802b2830);
  memset(&DAT_1802b2598,0,0x108);
  memset(&DAT_1802b2490,0,0x108);
  memset(&DAT_1802b2388,0,0x108);
  return &DAT_1802b22d0;
}

