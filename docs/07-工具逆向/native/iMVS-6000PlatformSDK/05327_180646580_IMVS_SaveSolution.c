
int IMVS_SaveSolution(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                     undefined4 param_5)

{
  undefined8 *puVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  undefined1 local_18 [16];
  
                    /* 0x646580  637  IMVS_SaveSolution */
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
        goto joined_r0x00018064660d;
      }
    }
  }
  return -0x1ffffffa;
joined_r0x00018064660d:
  if (puVar1 == (undefined8 *)*plVar4) {
LAB_18064661e:
    iVar3 = -0x1ffffffa;
LAB_180646623:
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
      iVar3 = FUN_180665c60(&DAT_180ca02d0,param_2,param_3,param_4,param_5);
      if (iVar3 == 0) {
        FUN_1800010b0(local_18);
        return 0;
      }
      goto LAB_180646623;
    }
    goto LAB_18064661e;
  }
  puVar1 = (undefined8 *)*puVar1;
  goto joined_r0x00018064660d;
}

