
void FUN_18001b690(longlong *param_1,uint *param_2,char *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char *_Dst;
  void *_Dst_00;
  size_t _Size;
  ulonglong uVar4;
  void *local_res10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar4 = (ulonglong)(int)((*param_3 != '\0') + 3);
  if (*param_2 <= uVar4) {
    lVar3 = puVar2[2];
    uVar4 = lVar3 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    _Dst = (char *)(lVar3 + puVar2[1]);
    if (*param_3 != '\0') {
      *_Dst = *param_3;
      _Dst = _Dst + 1;
    }
                    /* WARNING: Could not recover jumptable at 0x00018001b713. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    memmove(_Dst,*(void **)(param_3 + 8),3);
    return;
  }
  _Size = *param_2 - uVar4;
  lVar3 = puVar2[2];
  uVar4 = _Size + lVar3 + uVar4;
  if ((ulonglong)puVar2[3] < uVar4) {
    (**(code **)*puVar2)(puVar2,uVar4);
  }
  puVar2[2] = uVar4;
  cVar1 = (char)param_2[1];
  _Dst_00 = (void *)(puVar2[1] + lVar3);
  local_res10 = _Dst_00;
  if (param_2[2] == 2) {
    memset(_Dst_00,(int)cVar1,_Size);
    local_res10 = (void *)((longlong)_Dst_00 + _Size);
    FUN_18001b630(param_3,&local_res10);
    return;
  }
  if (param_2[2] == 3) {
    uVar4 = _Size >> 1;
    memset(_Dst_00,(int)cVar1,uVar4);
    local_res10 = (void *)((longlong)_Dst_00 + uVar4);
    FUN_18001b630(param_3,&local_res10);
    _Size = _Size - uVar4;
  }
  else {
    FUN_18001b630(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,_Size);
  return;
}

