
undefined8
FUN_1800e1f50(longlong param_1,char *param_2,void *param_3,int param_4,undefined4 *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  iVar2 = _stricmp(param_2,"DynamicInData");
  if (iVar2 == 0) {
    *param_5 = *(undefined4 *)(param_1 + 0x220);
    if (*(int *)(param_1 + 0x220) <= param_4) {
      memcpy(param_3,*(void **)(param_1 + 0x210),(longlong)*(int *)(param_1 + 0x220));
      return 0;
    }
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] Insufficient buffer length for input data, require %d bytes",
                    "CProcedure::GetDynamincIOData",0x4ce,*(undefined4 *)(param_1 + 0x220));
      return 0xe0000012;
    }
  }
  else {
    iVar2 = _stricmp(param_2,"DynamicOutData");
    if (iVar2 != 0) {
      return 0xe0000001;
    }
    *param_5 = *(undefined4 *)(param_1 + 0x238);
    if (*(int *)(param_1 + 0x238) <= param_4) {
      memcpy(param_3,*(void **)(param_1 + 0x228),(longlong)*(int *)(param_1 + 0x238));
      return 0;
    }
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] Insufficient buffer length for output data, require %d bytes",
                    "CProcedure::GetDynamincIOData",0x4db,*(undefined4 *)(param_1 + 0x238));
    }
  }
  return 0xe0000012;
}

