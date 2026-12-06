
undefined8 IMVS_ExecuteOnce(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  undefined8 uVar4;
  
                    /* 0x645f10  428  IMVS_ExecuteOnce */
  plVar2 = (longlong *)FUN_180645280();
  if (plVar2 != (longlong *)0x0) {
    plVar2 = (longlong *)*plVar2;
    plVar3 = (longlong *)*plVar2;
    for (plVar1 = plVar3; plVar1 != plVar2; plVar1 = (longlong *)*plVar1) {
      if (plVar1[2] == param_1) {
        if (plVar1[3] == 0) {
          return 0xe0000006;
        }
        if (plVar3 == plVar2) {
          return 0xe0000006;
        }
        while (plVar3[3] != plVar1[3]) {
          plVar3 = (longlong *)*plVar3;
          if (plVar3 == plVar2) {
            return 0xe0000006;
          }
        }
        if (plVar3[2] == 0) {
          return 0xe0000006;
        }
        if (plVar3[2] != param_1) {
          return 0xe0000006;
        }
        if ((DAT_180ca02c8 & 1) == 0) {
          DAT_180ca02c8 = DAT_180ca02c8 | 1;
          FUN_180660740();
          atexit((_func_5014 *)&LAB_180a2a970);
        }
        uVar4 = FUN_180664e10(&DAT_180ca02d0,param_2);
        return uVar4;
      }
    }
  }
  return 0xe0000006;
}

