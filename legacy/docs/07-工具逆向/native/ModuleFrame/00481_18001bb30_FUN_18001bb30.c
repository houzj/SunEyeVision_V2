
void FUN_18001bb30(longlong *param_1,uint *param_2,longlong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  char *_Dst;
  void *pvVar5;
  size_t _Size;
  void *local_res10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar4 = *(longlong *)(param_3[2] + 0x10) + (ulonglong)((char)param_3[1] != '\0');
  if (*param_2 <= uVar4) {
    lVar3 = puVar2[2];
    uVar4 = lVar3 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    _Dst = (char *)(lVar3 + puVar2[1]);
    if ((char)param_3[1] != '\0') {
      *_Dst = (char)param_3[1];
      _Dst = _Dst + 1;
      *param_3 = *param_3 + -1;
    }
    pvVar5 = *(void **)(param_3[2] + 8);
                    /* WARNING: Could not recover jumptable at 0x00018001bbc2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    memmove(_Dst,pvVar5,(*(longlong *)(param_3[2] + 0x10) - (longlong)pvVar5) + (longlong)pvVar5);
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
  pvVar5 = (void *)(puVar2[1] + lVar3);
  local_res10 = pvVar5;
  if (param_2[2] == 2) {
    memset(pvVar5,(int)cVar1,_Size);
    local_res10 = (void *)((longlong)pvVar5 + _Size);
    FUN_18001bad0(param_3,&local_res10);
    return;
  }
  if (param_2[2] == 3) {
    uVar4 = _Size >> 1;
    memset(pvVar5,(int)cVar1,uVar4);
    local_res10 = (void *)((longlong)pvVar5 + uVar4);
    FUN_18001bad0(param_3,&local_res10);
    _Size = _Size - uVar4;
  }
  else {
    FUN_18001bad0(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,_Size);
  return;
}

