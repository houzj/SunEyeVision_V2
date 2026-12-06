
undefined4 FUN_1801047e0(longlong param_1,FILE *param_2)

{
  int iVar1;
  long lVar2;
  void *_DstBuf;
  size_t sVar3;
  size_t _Count;
  
  FUN_180104680();
  fseek(param_2,0,0);
  iVar1 = fgetc(param_2);
  if (iVar1 == -1) {
    iVar1 = ferror(param_2);
    if (iVar1 != 0) {
      FUN_180104930(param_1,5,0);
      return *(undefined4 *)(param_1 + 0x6c);
    }
  }
  fseek(param_2,0,2);
  lVar2 = ftell(param_2);
  _Count = (size_t)lVar2;
  fseek(param_2,0,0);
  if (lVar2 == -1) {
    FUN_180104930(param_1,5,0,0);
    return *(undefined4 *)(param_1 + 0x6c);
  }
  if (lVar2 == 0) {
    FUN_180104930(param_1,0xd,0,0);
    return *(undefined4 *)(param_1 + 0x6c);
  }
  _DstBuf = operator_new(_Count + 1);
  *(void **)(param_1 + 0x98) = _DstBuf;
  sVar3 = fread(_DstBuf,1,_Count,param_2);
  if (sVar3 != _Count) {
    FUN_180104930(param_1,5,0);
    return *(undefined4 *)(param_1 + 0x6c);
  }
  *(undefined1 *)(_Count + *(longlong *)(param_1 + 0x98)) = 0;
  FUN_180104a40(param_1);
  return *(undefined4 *)(param_1 + 0x6c);
}

