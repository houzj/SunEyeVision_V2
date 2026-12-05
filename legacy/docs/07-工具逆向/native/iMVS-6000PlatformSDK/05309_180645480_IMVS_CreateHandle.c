
/* WARNING: Type propagation algorithm not settling */

undefined8 IMVS_CreateHandle(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  int local_48 [2];
  longlong local_40;
  longlong *local_38;
  undefined8 local_30;
  undefined1 local_28 [16];
  
                    /* 0x645480  410  IMVS_CreateHandle */
  local_30 = 0xfffffffffffffffe;
  plVar3 = (longlong *)FUN_180645280();
  if ((plVar3 == (longlong *)0x0) || (local_38 = plVar3, lVar5 = FUN_180645310(plVar3), lVar5 == 0))
  {
    uVar4 = 0xe0000001;
  }
  else {
    for (puVar1 = *(undefined8 **)*plVar3; puVar1 != (undefined8 *)*plVar3;
        puVar1 = (undefined8 *)*puVar1) {
      if (puVar1[2] == lVar5) {
        lVar2 = puVar1[3];
        if (lVar2 != 0) {
          FUN_180001070(local_28,lVar2);
          plVar3 = (longlong *)*plVar3;
          plVar6 = (longlong *)*plVar3;
          if (plVar6 == plVar3) goto LAB_180645590;
          goto LAB_180645530;
        }
        break;
      }
    }
    uVar4 = 0xe0000006;
  }
  return uVar4;
  while (plVar6 = (longlong *)*plVar6, plVar6 != plVar3) {
LAB_180645530:
    if (plVar6[3] == lVar2) {
      local_40 = plVar6[2];
      if ((local_40 != 0) && (local_40 == lVar5)) {
        local_48[0] = FUN_1806225d0(local_40,param_2,param_3);
        if (local_48[0] == 0) {
          *param_1 = lVar5;
          FUN_1800010b0(local_28);
          return 0;
        }
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_48,(ThrowInfo *)&DAT_180c23cc0);
      }
      goto LAB_180645599;
    }
  }
LAB_180645590:
  local_40 = 0;
LAB_180645599:
  local_48[1] = 0xe0000006;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_48 + 1,(ThrowInfo *)&DAT_180c23cc0);
}

