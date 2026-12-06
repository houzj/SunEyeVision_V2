
longlong FUN_18006e0c0(longlong *param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong local_res8;
  
  lVar2 = FUN_1800202d0();
  if (lVar2 != *param_1) {
    iVar1 = FUN_180020a60(param_2,lVar2 + 0x20);
    if (-1 < iVar1) {
      return lVar2 + 0x40;
    }
  }
  local_res8 = param_2;
  lVar3 = FUN_180071f90(param_1);
  FUN_180072000(param_1,&local_res8,lVar2,lVar3 + 0x20,lVar3);
  return local_res8 + 0x40;
}

