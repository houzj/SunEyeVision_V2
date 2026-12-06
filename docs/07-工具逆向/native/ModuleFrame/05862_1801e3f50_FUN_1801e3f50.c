
int FUN_1801e3f50(longlong *param_1,undefined8 *param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *_ArgList;
  HANDLE hThread;
  int iVar4;
  longlong *plVar5;
  uint _StackSize;
  undefined4 uVar6;
  longlong local_78;
  longlong lStack_70;
  longlong local_68;
  longlong lStack_60;
  undefined1 local_58 [16];
  undefined1 local_48 [32];
  
  _ArgList = (longlong *)0x0;
  iVar4 = 0xb;
  *(undefined4 *)(param_1 + 1) = 0;
  plVar5 = _ArgList;
  if (param_2 != (undefined8 *)0x0) {
    plVar5 = (longlong *)*param_2;
  }
  plVar3 = (longlong *)FUN_1801e7460(local_58);
  lVar1 = *plVar3;
  lVar2 = plVar3[1];
  if (lVar1 != 0) {
    uVar6 = *(undefined4 *)(lVar1 + 0x188);
    _ArgList = malloc(0x20);
    if (_ArgList != (longlong *)0x0) {
      _ArgList[2] = param_3;
      _ArgList[3] = param_4;
      *_ArgList = lVar1;
      _ArgList[1] = lVar2;
      if (plVar5 == (longlong *)0x0) {
        _StackSize = 0;
      }
      else {
        _StackSize = *(uint *)(plVar5 + 2);
        *(int *)(lVar1 + 0x184) = (int)plVar5[3];
        uVar6 = *(undefined4 *)((longlong)plVar5 + 0x1c);
        if ((int)plVar5[4] == 0) {
          plVar3 = (longlong *)FUN_1801e5980(local_48);
          uVar6 = *(undefined4 *)(*plVar3 + 0x188);
        }
      }
      *(undefined4 *)(lVar1 + 0x28) = 0;
      *(undefined8 *)(lVar1 + 0x58) = 0;
      hThread = (HANDLE)_beginthreadex((void *)0x0,_StackSize,FUN_1801e8100,_ArgList,4,
                                       (uint *)(lVar1 + 0x198));
      *(HANDLE *)(lVar1 + 8) = hThread;
      if (hThread != (HANDLE)0x0) {
        if (plVar5 != (longlong *)0x0) {
          local_78 = lVar1;
          lStack_70 = lVar2;
          FUN_1801e7bd0(&local_78,0,uVar6);
        }
        ResumeThread(hThread);
      }
      iVar4 = 0xb;
      if (hThread != (HANDLE)0x0) {
        iVar4 = 0;
      }
      if (iVar4 == 0) {
        *param_1 = lVar1;
        param_1[1] = lVar2;
        return 0;
      }
    }
  }
  local_68 = lVar1;
  lStack_60 = lVar2;
  FUN_1801e7d80(&local_68);
  if (_ArgList != (longlong *)0x0) {
    free(_ArgList);
  }
  return iVar4;
}

