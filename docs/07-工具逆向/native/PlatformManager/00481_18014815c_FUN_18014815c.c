
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18014815c(char *param_1,undefined8 param_2)

{
  char cVar1;
  byte bVar2;
  bool bVar3;
  longlong lVar4;
  undefined8 uVar5;
  uint uVar6;
  int iVar7;
  byte *pbVar8;
  byte abStackX_8 [8];
  
  cVar1 = *param_1;
  iVar7 = 0;
  bVar3 = false;
  pbVar8 = abStackX_8;
  abStackX_8[0] = 0;
  uVar5 = _UNK_1807c47a8;
  if (cVar1 != '\0') {
    do {
      param_1 = param_1 + 1;
      lVar4 = func_0x0001807460b2(&UNK_1807c47c0,(int)cVar1);
      if (lVar4 == 0) {
        if (cVar1 != 0x2e) {
          return _UNK_1807c47a8;
        }
        if (!bVar3) {
          return _UNK_1807c47a8;
        }
        if (iVar7 == 4) {
          return _UNK_1807c47a8;
        }
        pbVar8 = pbVar8 + 1;
        bVar3 = false;
        *pbVar8 = 0;
      }
      else {
        bVar2 = *pbVar8;
        uVar6 = ((uint)bVar2 + (uint)bVar2 * 4) * 2 + 0x7f83b840 + (int)lVar4;
        if ((bVar3) && (bVar2 == 0)) {
          return _UNK_1807c47a8;
        }
        if (0xff < uVar6) {
          return _UNK_1807c47a8;
        }
        *pbVar8 = (byte)uVar6;
        if (!bVar3) {
          iVar7 = iVar7 + 1;
          if (4 < iVar7) {
            return _UNK_1807c47a8;
          }
          bVar3 = true;
        }
      }
      cVar1 = *param_1;
    } while (cVar1 != '\0');
    uVar5 = _UNK_1807c47a8;
    if (3 < iVar7) {
      func_0x000180746604(param_2,abStackX_8,4);
      uVar5 = _UNK_1807c4800;
    }
  }
  return uVar5;
}

