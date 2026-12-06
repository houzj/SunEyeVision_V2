// rea decompile_all
// name: FUN_1800399b0
// address: 0x1800399b0
// body: available
// range: 0x1800399b0-0x180039ad7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_1800399b0(void)

{
  uint *puVar1;
  longlong lVar2;
  uint *puVar3;
  longlong *plVar4;
  uint uVar5;
  longlong lVar6;
  
  EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
  EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
  lVar6 = 0;
  if (DAT_18005f2dc == 0) {
    uVar5 = 0;
    if (DAT_18005f440 == 0) {
      uVar5 = 1;
    }
  }
  else {
    uVar5 = (uint)(DAT_18005f330[2] == 0);
  }
  LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
  puVar3 = DAT_18005f330;
  if (uVar5 == 0) {
    if (DAT_18005f2dc == 0) {
      plVar4 = (longlong *)FUN_18003b620();
      if ((longlong *)*plVar4 != (longlong *)0x0) {
        lVar6 = *(longlong *)*plVar4;
      }
      lVar6 = *(longlong *)
               (*(longlong *)
                 (*(longlong *)(lVar6 + 8) +
                 ((ulonglong)plVar4[2] >> 1 & *(longlong *)(lVar6 + 0x10) - 1U) * 8) +
               (ulonglong)((uint)plVar4[2] & 1) * 8);
      DAT_18005f440 = DAT_18005f440 + -1;
      if (DAT_18005f440 == 0) {
        DAT_18005f438 = 0;
      }
      else {
        DAT_18005f438 = DAT_18005f438 + 1;
      }
    }
    else if (DAT_18005f330[2] != 0) {
      lVar2 = *(longlong *)(DAT_18005f330 + (ulonglong)*DAT_18005f330 * 2 + 4);
      if (lVar2 != 0) {
        puVar1 = DAT_18005f330 + (ulonglong)*DAT_18005f330 * 2 + 4;
        puVar1[0] = 0;
        puVar1[1] = 0;
        *puVar3 = *puVar3 + 1;
        uVar5 = *puVar3;
        if (99999 < *puVar3) {
          uVar5 = 0;
        }
        puVar3[2] = puVar3[2] - 1;
        *puVar3 = uVar5;
        lVar6 = lVar2;
      }
    }
    LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
    return lVar6;
  }
  LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
  return 0;
}

