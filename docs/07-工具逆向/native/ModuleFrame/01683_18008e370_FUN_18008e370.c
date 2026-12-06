
void FUN_18008e370(void)

{
  int iVar1;
  
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  if ((DAT_1802b3c00 & 1) == 0) {
    DAT_1802b3c00 = DAT_1802b3c00 | 1;
    FUN_1800b4c80();
    atexit(FUN_180202f30);
  }
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  if ((DAT_1802b3d60 & 1) == 0) {
    DAT_1802b3d60 = DAT_1802b3d60 | 1;
    FUN_18007cb00();
    atexit((_func_5014 *)&LAB_180203080);
  }
  FUN_18008ec00();
  if ((DAT_1802b3df8 & 1) == 0) {
    DAT_1802b3df8 = DAT_1802b3df8 | 1;
    FUN_1800eca40();
    atexit(FUN_180203140);
  }
  FUN_18008ecc0();
  if ((DAT_1802b3ec0 & 1) == 0) {
    DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
    FUN_18009b460();
    atexit((_func_5014 *)&LAB_1802031f0);
  }
  if ((DAT_1802b3f20 & 1) == 0) {
    DAT_1802b3f20 = DAT_1802b3f20 | 1;
    FUN_1800af7e0();
    atexit(FUN_180203200);
  }
  if ((DAT_1802b3f70 & 1) == 0) {
    DAT_1802b3f70 = DAT_1802b3f70 | 1;
    FUN_180093940();
    atexit(FUN_1802032e0);
  }
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  if ((DAT_1802b4080 & 1) == 0) {
    DAT_1802b4080 = DAT_1802b4080 | 1;
    FUN_180083100();
    atexit(thunk_FUN_1800831d0);
  }
  if ((DAT_1802b40c0 & 1) == 0) {
    DAT_1802b40c0 = DAT_1802b40c0 | 1;
    atexit((_func_5014 *)&DAT_1802033b0);
  }
  if ((DAT_1802b40c4 & 1) == 0) {
    DAT_1802b40c4 = DAT_1802b40c4 | 1;
    FUN_1800bd270();
    atexit((_func_5014 *)&LAB_1802033c0);
  }
  if ((DAT_1802b4120 & 1) == 0) {
    DAT_1802b4120 = DAT_1802b4120 | 1;
    FUN_1800e39c0();
    atexit(thunk_FUN_1800e3ac0);
  }
  if ((DAT_1802b4158 & 1) == 0) {
    DAT_1802b4158 = DAT_1802b4158 | 1;
    FUN_1800e88e0();
    atexit(thunk_FUN_18008ef40);
  }
  if ((DAT_1802b4550 & 1) == 0) {
    DAT_1802b4550 = DAT_1802b4550 | 1;
    LOCK();
    DAT_1802b4554 = 0;
    UNLOCK();
  }
  FUN_18008fb60();
  if ((DAT_1802b4570 & 1) == 0) {
    DAT_1802b4570 = DAT_1802b4570 | 1;
    iVar1 = _Mtx_init(&DAT_1802b4578,2);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    atexit((_func_5014 *)&LAB_1802035f0);
  }
  FUN_18008fc30();
  FUN_18008fcb0(0,0);
  return;
}

