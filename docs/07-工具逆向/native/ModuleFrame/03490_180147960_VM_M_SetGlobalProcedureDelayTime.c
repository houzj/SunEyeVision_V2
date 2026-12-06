
undefined8 VM_M_SetGlobalProcedureDelayTime(uint param_1)

{
  char cVar1;
  undefined8 uVar2;
  
                    /* 0x147960  190  VM_M_SetGlobalProcedureDelayTime */
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,2,"[%s@%d] SetGlobalProcedureDelayTime %d",
                  "VM_M_SetGlobalProcedureDelayTime",0xb1f,param_1);
  }
  if (param_1 < 0x3e9) {
    DAT_1802b2298 = param_1;
    return 0;
  }
  return 0xe0000001;
}

