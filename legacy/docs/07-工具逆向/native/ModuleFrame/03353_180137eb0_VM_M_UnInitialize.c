
undefined8 VM_M_UnInitialize(void)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 local_18 [8];
  longlong *local_10;
  
                    /* 0x137eb0  238  VM_M_UnInitialize */
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit][Begin]","VM_M_UnInitialize",0xdc);
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ControlDelegate","VM_M_UnInitialize",0xdd);
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  iVar4 = _Mtx_lock(&DAT_1802b2320);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  DAT_1802b22f2 = 1;
  iVar4 = _Mtx_unlock(&DAT_1802b2320);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] StopRunProcedure","VM_M_UnInitialize",0xe0);
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  FUN_180043cd0(&DAT_1802b22d0,10999);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ReportNotifyEvent","VM_M_UnInitialize",0xe2);
  }
  FUN_18003bcf0(4);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] Stop DelayQueue","VM_M_UnInitialize",0xe4);
  }
  if ((DAT_1802b4230 & 1) == 0) {
    DAT_1802b4230 = DAT_1802b4230 | 1;
    FUN_18007fb80();
    atexit(thunk_FUN_18007fd40);
  }
  FUN_18007ff80(&DAT_1802b4240);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] CleanUp","VM_M_UnInitialize",0xe6);
  }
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
  FUN_180109590(&DAT_1802b2890);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] DelayQueue","VM_M_UnInitialize",0xe8);
  }
  if ((DAT_1802b4230 & 1) == 0) {
    DAT_1802b4230 = DAT_1802b4230 | 1;
    FUN_18007fb80();
    atexit(thunk_FUN_18007fd40);
  }
  FUN_18007fe70(&DAT_1802b4240);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ModuleLoader","VM_M_UnInitialize",0xea);
  }
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  FUN_1800b6fc0(&DAT_1802b3ad0);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] PreLoadResource","VM_M_UnInitialize",0xec);
  }
  if ((DAT_1802b3e48 & 1) == 0) {
    DAT_1802b3e48 = DAT_1802b3e48 | 1;
    FUN_1800dade0();
    atexit((_func_5014 *)&LAB_1802031e0);
  }
  FUN_1800db670(&DAT_1802b3e50);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ThreadPool","VM_M_UnInitialize",0xee);
  }
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  FUN_1800fbe10(&DAT_1802b3998);
  FUN_1800fbe10(&DAT_1802b3a10);
  FUN_1800fd130(&DAT_1802b3a88);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] LogLevelWatcher","VM_M_UnInitialize",0xf0);
  }
  if ((DAT_1802b3d08 & 1) == 0) {
    DAT_1802b3d08 = DAT_1802b3d08 | 1;
    FUN_1800a9c80();
    atexit((_func_5014 *)&LAB_180203070);
  }
  FUN_1800aa720(&DAT_1802b3d10);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ModuleRstDispatcher","VM_M_UnInitialize",0xf2);
  }
  puVar6 = (undefined8 *)FUN_1800d3740(local_18);
  FUN_1800d3fc0(*puVar6);
  if (local_10 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_10 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_10)(local_10);
      LOCK();
      piVar2 = (int *)((longlong)local_10 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_10 + 8))(local_10);
      }
    }
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] MemPoolForProcess","VM_M_UnInitialize",0xf4);
  }
  if ((DAT_1802b3f20 & 1) == 0) {
    DAT_1802b3f20 = DAT_1802b3f20 | 1;
    FUN_1800af7e0();
    atexit(FUN_180203200);
  }
  FUN_1800af9a0(&DAT_1802b3f30);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] GlobalVarRWLock","VM_M_UnInitialize",0xf6);
  }
  FUN_1801e5300(&DAT_1802b2208);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] ModulePathResolver","VM_M_UnInitialize",0xf8);
  }
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  FUN_1800c3d80(&DAT_1802b3fe0);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] CallbackMgr","VM_M_UnInitialize",0xfa);
  }
  FUN_1801e5300(&DAT_1802b2178);
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit] GetSafePointerResultCache","VM_M_UnInitialize",0xfc);
  }
  if ((DAT_1802b4358 & 1) == 0) {
    DAT_1802b4358 = DAT_1802b4358 | 1;
    FUN_18008f1a0();
    atexit(thunk_FUN_18008f260);
  }
  FUN_1800ee8e0(&DAT_1802b4360);
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  iVar4 = _Mtx_lock(&DAT_1802b2320);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  DAT_1802b22f2 = 0;
  iVar4 = _Mtx_unlock(&DAT_1802b2320);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] [Deinit][End]","VM_M_UnInitialize",0xff);
  }
  uVar5 = FUN_18001db50();
  FUN_18001d950(uVar5);
  return 0;
}

