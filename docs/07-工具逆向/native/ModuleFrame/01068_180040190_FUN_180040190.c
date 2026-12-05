
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180040190(void)

{
  BOOL BVar1;
  undefined8 *local_res8;
  undefined *local_res10;
  
  local_res8 = &DAT_1802b22d0;
  if (DAT_1802b22d0 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b22d0);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b22d8 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b22d8);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b22e0 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b22e0);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b22e8 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b22e8);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b26d0 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b26d0);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b26d8 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b26d8);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b26e0 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b26e0);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b26e8 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b26e8);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2750 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2750);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2758 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2758);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2760 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2760);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2768 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2768);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2820 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2820);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2818 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2818);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (DAT_1802b2828 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b2828);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  FUN_1800587e0();
  FUN_1800587e0();
  FUN_1800400a0(&DAT_1802b2830);
  local_res10 = &DAT_1802b27e0;
  _DAT_1802b27e0 = framework::SolutionConfig::vftable;
  FUN_180006b00(&DAT_1802b27f8);
  FUN_180001b70(&DAT_1802b27e8);
  _DAT_1802b27e0 = google::protobuf::MessageLite::vftable;
  FUN_18006ef40(&DAT_1802b27d0,&local_res8,*DAT_1802b27d0,DAT_1802b27d0);
  operator_delete(DAT_1802b27d0);
  FUN_1800400a0(&DAT_1802b2778);
  FUN_1800400a0(&DAT_1802b26f8);
  FUN_18006e8a0(&DAT_1802b26b0);
  FUN_18006ed20(&DAT_1802b26a0,&local_res8,*DAT_1802b26a0,DAT_1802b26a0);
  operator_delete(DAT_1802b26a0);
  FUN_1800400a0(&DAT_1802b2330);
  _Mtx_destroy(&DAT_1802b2320);
  if (0xf < DAT_1802b2310) {
    operator_delete((void *)CONCAT71(DAT_1802b22f8._1_7_,(undefined1)DAT_1802b22f8));
  }
  DAT_1802b2310 = 0xf;
  _DAT_1802b2308 = 0;
  DAT_1802b22f8._0_1_ = 0;
  return;
}

