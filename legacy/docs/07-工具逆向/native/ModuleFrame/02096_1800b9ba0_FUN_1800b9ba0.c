
void FUN_1800b9ba0(longlong param_1)

{
  undefined8 uVar1;
  char cVar2;
  DWORD DVar3;
  DWORD DVar4;
  BOOL BVar5;
  
  DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x128),0xffffffff);
  if (((DVar3 & 0xffffff7f) != 0) &&
     (((DVar4 = 0x102, DVar3 == 0x102 || (DVar4 = GetLastError(), DVar4 != 0)) &&
      (cVar2 = FUN_18001dbc0(4), cVar2 != '\0')))) {
    uVar1 = FUN_18001db50();
    FUN_180015b40(uVar1,4,"[%s@%d] Wait failed, return code=0x%x","CVirtualTargetNode::WaitWorkDone"
                  ,0x21b,DVar4);
  }
  BVar5 = ResetEvent(*(HANDLE *)(param_1 + 0x128));
  if (BVar5 != 0) {
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x0001800b9c36. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  GetLastError();
  return;
}

