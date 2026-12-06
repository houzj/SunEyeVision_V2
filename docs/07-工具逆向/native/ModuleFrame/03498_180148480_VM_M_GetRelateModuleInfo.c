
void VM_M_GetRelateModuleInfo(undefined4 param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
                    /* 0x148480  137  VM_M_GetRelateModuleInfo */
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,0,"[%s@%d] VM_M_GetRelateModuleInfo(nContainerId=%d)",
                  "VM_M_GetRelateModuleInfo",0xb89,param_1);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18011a9b0(&DAT_1802b2890,param_1,param_2);
  return;
}

