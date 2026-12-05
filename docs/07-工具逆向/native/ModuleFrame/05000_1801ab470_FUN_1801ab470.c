
void FUN_1801ab470(longlong param_1,longlong param_2)

{
  void *_Memory;
  ulonglong uVar1;
  longlong lVar2;
  void *_Dst;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined1 local_40 [40];
  
  _Memory = *(void **)(param_1 + 0x20);
  uVar1 = *(ulonglong *)(param_1 + 8);
  *(longlong *)(param_1 + 8) = param_2;
  if (*(longlong *)(param_1 + 0x28) == 0) {
    _Dst = malloc(param_2 * 8);
  }
  else {
    _Dst = (void *)FUN_1801a7550();
  }
  memset(_Dst,0,param_2 * 8);
  uVar4 = *(ulonglong *)(param_1 + 0x18);
  *(void **)(param_1 + 0x20) = _Dst;
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_1 + 8);
  for (; uVar4 < uVar1; uVar4 = uVar4 + 1) {
    lVar5 = *(longlong *)((longlong)_Memory + uVar4 * 8);
    if (lVar5 != 0) {
      if (lVar5 == *(longlong *)((longlong)_Memory + (uVar4 ^ 1) * 8)) {
        FUN_1801acaf0(param_1,_Memory,uVar4);
        uVar4 = uVar4 + 1;
      }
      else {
        do {
          lVar2 = *(longlong *)(lVar5 + 0x18);
          lVar3 = FUN_1801a8c00(param_1,lVar5);
          FUN_1801ab0c0(param_1,local_40,
                        *(longlong *)(param_1 + 0x10) + lVar3 & *(longlong *)(param_1 + 8) - 1U,
                        lVar5);
          lVar5 = lVar2;
        } while (lVar2 != 0);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x28) == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801ab592. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(_Memory);
    return;
  }
  return;
}

