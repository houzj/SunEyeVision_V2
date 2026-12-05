
int IMVS_DisConnectOneModule(longlong param_1,undefined4 param_2,undefined4 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  undefined1 local_18 [16];
  
                    /* 0x645d30  426  IMVS_DisConnectOneModule */
  plVar4 = (longlong *)FUN_180645280();
  if (plVar4 != (longlong *)0x0) {
    for (puVar1 = *(undefined8 **)*plVar4; puVar1 != (undefined8 *)*plVar4;
        puVar1 = (undefined8 *)*puVar1) {
      if (puVar1[2] == param_1) {
        lVar2 = puVar1[3];
        if (lVar2 == 0) {
          return -0x1ffffffa;
        }
        FUN_180001070(local_18,lVar2);
        puVar1 = *(undefined8 **)*plVar4;
        goto joined_r0x000180645dbd;
      }
    }
  }
  return -0x1ffffffa;
joined_r0x000180645dbd:
  if (puVar1 == (undefined8 *)*plVar4) {
LAB_180645dce:
    iVar3 = -0x1ffffffa;
LAB_180645dd3:
    FUN_1800010b0(local_18);
    return iVar3;
  }
  if (puVar1[3] == lVar2) {
    if ((puVar1[2] != 0) && (puVar1[2] == param_1)) {
      if ((DAT_180ca02c8 & 1) == 0) {
        DAT_180ca02c8 = DAT_180ca02c8 | 1;
        FUN_180660740();
        atexit((_func_5014 *)&LAB_180a2a970);
      }
      iVar3 = FUN_180664a80(&DAT_180ca02d0,param_2,param_3);
      if (iVar3 == 0) {
        FUN_1800010b0(local_18);
        return 0;
      }
      goto LAB_180645dd3;
    }
    goto LAB_180645dce;
  }
  puVar1 = (undefined8 *)*puVar1;
  goto joined_r0x000180645dbd;
}

