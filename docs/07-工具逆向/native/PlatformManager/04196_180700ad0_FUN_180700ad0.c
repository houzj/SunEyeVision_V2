
/* WARNING: Removing unreachable block (ram,0x000180700c45) */
/* WARNING: Removing unreachable block (ram,0x000180700c63) */

longlong * FUN_180700ad0(longlong *param_1,longlong *param_2)

{
  byte bVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong *plVar4;
  byte *pbVar5;
  byte *pbVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  
  lVar3 = param_1[1];
  uVar9 = 0;
  pbVar5 = (byte *)*param_1;
  uVar8 = uVar9;
  uVar10 = uVar9;
  if (0 < lVar3) {
    do {
      uVar7 = (int)uVar8 + 1;
      uVar10 = uVar10 + (longlong)*(char *)((ulonglong)*pbVar5 + 0x180852070);
      pbVar5 = pbVar5 + 1;
      uVar8 = (ulonglong)uVar7;
    } while ((int)uVar7 < lVar3);
  }
  if (uVar10 == param_1[1]) {
    plVar4 = (longlong *)FUN_180581e20(param_2,*param_1);
  }
  else {
    uVar2 = param_2[2];
    uVar8 = uVar10 + uVar2;
    if (uVar2 < uVar8) {
      plVar4 = (longlong *)FUN_180581f70(param_2,uVar8 - uVar2,0,uVar10,(byte *)*param_1,lVar3);
    }
    else {
      param_2[2] = uVar8;
      if ((ulonglong)param_2[3] < 0x10) {
        *(undefined1 *)((longlong)param_2 + uVar8) = 0;
        plVar4 = param_2;
      }
      else {
        plVar4 = (longlong *)*param_2;
        *(undefined1 *)((longlong)plVar4 + uVar8) = 0;
      }
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (longlong *)*param_2;
    }
    pbVar5 = (byte *)((longlong)param_2 + uVar2);
    uVar8 = uVar9;
    if (0 < param_1[1]) {
      do {
        bVar1 = *(byte *)(uVar8 + *param_1);
        switch(bVar1) {
        case 9:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x74;
          pbVar6 = pbVar5 + 2;
          break;
        case 10:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x6e;
          pbVar6 = pbVar5 + 2;
          break;
        default:
          if ((byte)(bVar1 - 0x20) < 0x5f) {
            *pbVar5 = bVar1;
            pbVar6 = pbVar5 + 1;
          }
          else {
            *pbVar5 = 0x5c;
            pbVar5[1] = (bVar1 >> 6) + 0x30;
            pbVar5[2] = (char)((int)(bVar1 & 0x8000003f) >> 3) + 0x30;
            pbVar6 = pbVar5 + 4;
            pbVar5[3] = (bVar1 & 7) + 0x30;
          }
          break;
        case 0xd:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x72;
          pbVar6 = pbVar5 + 2;
          break;
        case 0x22:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x22;
          pbVar6 = pbVar5 + 2;
          break;
        case 0x27:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x27;
          pbVar6 = pbVar5 + 2;
          break;
        case 0x5c:
          pbVar5[0] = 0x5c;
          pbVar5[1] = 0x5c;
          pbVar6 = pbVar5 + 2;
        }
        uVar7 = (int)uVar9 + 1;
        uVar9 = (ulonglong)uVar7;
        plVar4 = (longlong *)(longlong)(int)uVar7;
        pbVar5 = pbVar6;
        uVar8 = uVar8 + 1;
      } while ((longlong)plVar4 < param_1[1]);
    }
  }
  return plVar4;
}

