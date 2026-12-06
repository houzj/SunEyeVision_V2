
undefined8
IMVS_SetParamValueForImageSource
          (longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  undefined8 uVar6;
  
                    /* 0x6469a0  671  IMVS_SetParamValueForImageSource */
  plVar5 = (longlong *)FUN_180645280();
  if (plVar5 != (longlong *)0x0) {
    puVar1 = (undefined8 *)*plVar5;
    puVar2 = (undefined8 *)*puVar1;
    for (puVar3 = puVar2; puVar3 != puVar1; puVar3 = (undefined8 *)*puVar3) {
      if (puVar3[2] == param_1) {
        if (puVar3[3] == 0) {
          return 0xe0000006;
        }
        while( true ) {
          if (puVar2 == puVar1) {
            return 0xe0000006;
          }
          if (puVar2[3] == puVar3[3]) break;
          puVar2 = (undefined8 *)*puVar2;
        }
        lVar4 = puVar2[2];
        if (lVar4 == 0) {
          return 0xe0000006;
        }
        if (lVar4 != param_1) {
          return 0xe0000006;
        }
        uVar6 = FUN_180622a80(lVar4,param_2,param_3,param_4);
        return uVar6;
      }
    }
  }
  return 0xe0000006;
}

