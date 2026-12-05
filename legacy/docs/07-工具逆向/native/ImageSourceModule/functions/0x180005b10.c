// rea decompile_all
// name: FUN_180005b10
// address: 0x180005b10
// body: available
// range: 0x180005b10-0x180005c85 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180005b10(longlong *param_1,byte *param_2,char param_3)

{
  int iVar1;
  byte *pbVar2;
  byte *pbVar3;
  longlong lVar4;
  longlong lVar5;
  
  if ((char)param_1[0x11] == '\0') {
    lVar5 = -1;
    do {
      lVar5 = lVar5 + 1;
    } while (param_2[lVar5] != 0);
                    /* WARNING: Could not recover jumptable at 0x000180005c82. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)(*param_1 + 0x68))();
    return;
  }
  lVar5 = (longlong)param_1 + 0xca;
  if (param_3 == '\0') {
    lVar5 = (longlong)param_1 + 0x8a;
  }
  pbVar3 = param_2;
  if (*param_2 != 0) {
    do {
      if (((byte)(*pbVar3 - 1) < 0x3f) && (*(char *)((ulonglong)*pbVar3 + lVar5) != '\0')) {
        for (; param_2 < pbVar3; param_2 = param_2 + iVar1) {
          iVar1 = (int)((longlong)pbVar3 - (longlong)param_2);
          if (0x7fffffff < (ulonglong)((longlong)pbVar3 - (longlong)param_2)) {
            iVar1 = 0x7fffffff;
          }
          (**(code **)(*param_1 + 0x68))(param_1,param_2,(longlong)iVar1);
        }
        lVar4 = 0;
        pbVar2 = &DAT_18002e13c;
        do {
          if (*pbVar2 == *pbVar3) {
            (**(code **)(*param_1 + 0x70))(param_1,0x26);
            (**(code **)(*param_1 + 0x68))
                      (param_1,(&PTR_DAT_18002e130)[lVar4 * 2],
                       (longlong)(int)(&DAT_18002e138)[lVar4 * 4]);
            (**(code **)(*param_1 + 0x70))(param_1,0x3b);
            break;
          }
          pbVar2 = pbVar2 + 0x10;
          lVar4 = lVar4 + 1;
        } while ((longlong)pbVar2 < 0x18002e18c);
        param_2 = param_2 + 1;
      }
      pbVar3 = pbVar3 + 1;
    } while (*pbVar3 != 0);
    if (param_2 < pbVar3) {
      iVar1 = (int)((longlong)pbVar3 - (longlong)param_2);
      if (0x7fffffff < (ulonglong)((longlong)pbVar3 - (longlong)param_2)) {
        iVar1 = 0x7fffffff;
      }
      (**(code **)(*param_1 + 0x68))(param_1,param_2,(longlong)iVar1);
    }
  }
  return;
}

