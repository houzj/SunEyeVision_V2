
ulonglong FUN_1801990f0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined **ppuStack_20;
  code *pcStack_18;
  undefined1 uStack_10;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x10);
  if (*(int *)(lVar1 + 0x7c) == 3) {
    if (DAT_1802b15d8 != 2) {
      ppuStack_20 = google::protobuf::internal::FunctionClosure0::vftable;
      pcStack_18 = FUN_180199550;
      uStack_10 = 0;
      FUN_18016e380(&DAT_1802b15d8,&ppuStack_20,lVar1,param_4,0xfffffffffffffffe);
      FUN_180193c30(&ppuStack_20);
    }
    return DAT_1802b15d0;
  }
  if (*(int *)(param_1 + 0x30) == -1) {
    if ((*(byte *)(*(int *)(param_1 + 0x38) + param_2) & 1) != 0) {
      return *(ulonglong *)(*(int *)(param_1 + 0x38) + param_2) & 0xfffffffffffffffe;
    }
    uVar2 = FUN_1801a5af0();
    return uVar2;
  }
  return *(int *)(param_1 + 0x30) + param_2;
}

