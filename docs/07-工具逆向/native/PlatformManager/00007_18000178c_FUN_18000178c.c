
undefined1 * FUN_18000178c(byte *param_1)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  int iVar4;
  int iVar5;
  byte *pbVar6;
  byte bVar7;
  
  iVar5 = 0;
  if (param_1 == (byte *)0x0) {
    puVar1 = (undefined1 *)FUN_1800010d8(&UNK_180776670);
  }
  else {
    bVar7 = *param_1;
    pbVar6 = param_1;
    while ((iVar4 = iVar5, bVar7 != 0 && (iVar4 = iVar5 + 1, iVar4 != 0))) {
      lVar2 = func_0x0001807460b2(&UNK_180776668,bVar7);
      if (lVar2 == 0) {
        if (bVar7 < 0x20) {
          iVar4 = iVar5 + 6;
        }
      }
      else {
        iVar4 = iVar5 + 2;
      }
      iVar5 = iVar4;
      pbVar6 = pbVar6 + 1;
      bVar7 = *pbVar6;
    }
    puVar3 = (undefined1 *)(*pcRam00000001808521f8)((longlong)(iVar4 + 3));
    puVar1 = (undefined1 *)0x0;
    if (puVar3 != (undefined1 *)0x0) {
      *puVar3 = 0x22;
      pbVar6 = puVar3 + 1;
      do {
        while( true ) {
          while( true ) {
            if (*param_1 == 0) {
              pbVar6[0] = 0x22;
              pbVar6[1] = 0;
              return puVar3;
            }
            bVar7 = *param_1;
            if (((bVar7 < 0x20) || (bVar7 == 0x22)) || (bVar7 == 0x5c)) break;
            *pbVar6 = bVar7;
            pbVar6 = pbVar6 + 1;
            param_1 = param_1 + 1;
          }
          *pbVar6 = 0x5c;
          bVar7 = *param_1;
          param_1 = param_1 + 1;
          if (bVar7 != 8) break;
          pbVar6[1] = 0x62;
code_r0x00018000189c:
          pbVar6 = pbVar6 + 2;
        }
        if (bVar7 == 9) {
          pbVar6[1] = 0x74;
          goto code_r0x00018000189c;
        }
        if (bVar7 == 10) {
          pbVar6[1] = 0x6e;
          goto code_r0x00018000189c;
        }
        if (bVar7 == 0xc) {
          pbVar6[1] = 0x66;
          goto code_r0x00018000189c;
        }
        if (bVar7 == 0xd) {
          pbVar6[1] = 0x72;
          goto code_r0x00018000189c;
        }
        if (bVar7 == 0x22) {
          pbVar6[1] = 0x22;
          goto code_r0x00018000189c;
        }
        if (bVar7 == 0x5c) {
          pbVar6[1] = 0x5c;
          goto code_r0x00018000189c;
        }
        func_0x000180746616(pbVar6 + 1,&UNK_180776660);
        pbVar6 = pbVar6 + 6;
      } while( true );
    }
  }
  return puVar1;
}

