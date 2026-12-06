
/* WARNING: Removing unreachable block (ram,0x0001801509a1) */
/* WARNING: Removing unreachable block (ram,0x0001801509b8) */
/* WARNING: Removing unreachable block (ram,0x0001801509cf) */
/* WARNING: Removing unreachable block (ram,0x0001801509bf) */
/* WARNING: Removing unreachable block (ram,0x0001801509a8) */

bool FUN_180150900(undefined8 param_1,char *param_2,longlong param_3,longlong param_4,
                  longlong *param_5,longlong param_6,longlong param_7,longlong *param_8)

{
  ushort uVar1;
  longlong lVar2;
  int iVar3;
  byte *pbVar4;
  int iVar5;
  byte bVar6;
  
  *param_5 = param_3;
  *param_8 = param_6;
  lVar2 = *param_5;
  while ((lVar2 != param_4 && (*param_8 != param_7))) {
    uVar1 = *(ushort *)*param_5;
    if (0x10ffff < uVar1) {
      return (bool)2;
    }
    if (uVar1 < 0x80) {
      bVar6 = (byte)uVar1;
      iVar5 = 0;
    }
    else if (uVar1 < 0x800) {
      iVar5 = 1;
      bVar6 = (byte)(uVar1 >> 6) | 0xc0;
    }
    else {
      iVar5 = 2;
      bVar6 = (byte)(uVar1 >> 0xc) | 0xe0;
    }
    if (*param_2 == '\0') {
      *param_2 = '\x01';
    }
    if (param_7 - *param_8 < (longlong)(iVar5 + 1)) break;
    *param_5 = *param_5 + 2;
    *(byte *)*param_8 = bVar6;
    *param_8 = *param_8 + 1;
    pbVar4 = (byte *)*param_8;
    if (iVar5 != 0) {
      iVar3 = iVar5 * 6;
      do {
        iVar3 = iVar3 + -6;
        iVar5 = iVar5 + -1;
        *pbVar4 = (byte)(uVar1 >> ((byte)iVar3 & 0x1f)) & 0x3f | 0x80;
        *param_8 = *param_8 + 1;
        pbVar4 = (byte *)*param_8;
      } while (0 < iVar5);
    }
    lVar2 = *param_5;
  }
  return param_3 == *param_5;
}

